using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewPlatform.Models;
using System.Threading.Tasks;
using System.Linq;

namespace NewPlatform.Controllers
{
    public class SupplierController : Controller
    {
        private readonly AppDbContext _context;

        public SupplierController(AppDbContext context)
        {
            _context = context;
        }

        // 🔹 جلب SupplierId من Session
        private int? GetSupplierId()
        {
            return HttpContext.Session.GetInt32("SupplierId");
        }

        // 🔹 عرض الطلبات الجديدة (Pending)
        public async Task<IActionResult> Orders()
        {
            var supplierId = GetSupplierId();
            if (supplierId == null)
                return RedirectToAction("Login", "Account");

            var orders = await _context.Orders
                .Include(o => o.Client)
                    .ThenInclude(c => c.User) // مهم لتجنب Null
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Where(o => o.SupplierId == supplierId && o.OrderStatus == "Pending")
                .ToListAsync();

            return View(orders);
        }

        // 🔹 المورد يوافق على الطلب
        [HttpPost]
        public async Task<IActionResult> ApproveOrder([FromBody] ApproveOrderRequest request)
        {
            var supplierId = GetSupplierId();
            if (supplierId == null) return Unauthorized();

            var order = await _context.Orders
                .Include(o => o.Client)
                    .ThenInclude(c => c.User)
                .FirstOrDefaultAsync(o => o.OrderId == request.OrderId && o.SupplierId == supplierId);

            if (order == null) return NotFound();

            // تحديث الحالة
            order.OrderStatus = "Approved";
            await _context.SaveChangesAsync();

            // إرسال إشعار للعميل
            await SendCustomerNotification(order);

            return Ok(new { message = "تمت الموافقة وإرسال الإشعار للعميل" });
        }

        // 🔹 دالة إرسال إشعار للعميل (WhatsApp أو SMS)
        private async Task SendCustomerNotification(Order order)
        {
            var clientPhone = order.Client.User.Phone;
            var clientName = order.Client.User.FullName;

            string message = $"مرحبًا {clientName}, " +
                             $"تمت الموافقة على طلبك رقم {order.OrderId}. " +
                             $"يرجى تسديد قيمة الطلب عبر أحد الحسابات المتاحة.";

            // TODO: ربط API خارجي لإرسال الرسائل (مثل Twilio)
            await Task.CompletedTask;
        }
    }

    // 🔹 DTO صغير لاستقبال JSON من View
    public class ApproveOrderRequest
    {
        public int OrderId { get; set; }
    }
}
