using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewPlatform.cartvm;
using NewPlatform.Models;
using NewPlatform.cartvm;
using Microsoft.AspNetCore.Http;
namespace NewPlatform.Controllers
{
    public class OrderController : Controller
    {
        private readonly AppDbContext _context;

        public OrderController(AppDbContext context)
        {
            _context = context;
        }

        // جلب ClientId من Session
        private int? GetClientId()
        {
            return HttpContext.Session.GetInt32("ClientId");
        }

        // 🔹 عرض صفحة Checkout (مراجعة فقط)
        [HttpGet]
        public async Task<IActionResult> Checkout(int supplierId)
        {
            var clientId = GetClientId();
            if (clientId == null)
                return RedirectToAction("Login", "Account");

            // التحقق من المورد
            var supplier = await _context.Suppliers
                .FirstOrDefaultAsync(s => s.SupplierId == supplierId);

            if (supplier == null)
                return NotFound();

            // جلب عناصر السلة لهذا المورد فقط
            var items = await _context.CartItems
                .Include(ci => ci.Product)
                .Include(ci => ci.Cart)
                .Where(ci =>
                    ci.Cart.ClientId == clientId &&
                    ci.Product.SupplierId == supplierId)
                .ToListAsync();

            if (!items.Any())
                return RedirectToAction("Index", "Cart");

            var vm = new CheckoutViewModel
            {
                Supplier = supplier,
                Items = items
            };

            return View(vm);
        }
        // ===============================
        // POST: تأكيد الطلب
        // ===============================
        [HttpPost]
        public async Task<IActionResult> Checkout(int supplierId, CheckoutViewModel model)
        {
            var clientId = GetClientId();
            if (clientId == null)
                return RedirectToAction("Login", "Account");

            if (string.IsNullOrEmpty(model.DeliveryAddress) || model.DeliveryDate == null)
            {
                ModelState.AddModelError("", "يرجى إدخال العنوان وتاريخ التسليم");
                return View(model);
            }

            // جلب عناصر السلة الخاصة بهذا المورد
            var cartItems = await _context.CartItems
                .Include(ci => ci.Product)
                .Include(ci => ci.Cart)
                .Where(ci =>
                    ci.Cart.ClientId == clientId &&
                    ci.Product.SupplierId == supplierId)
                .ToListAsync();

            if (!cartItems.Any())
                return RedirectToAction("Index", "Cart");

            // حساب الإجمالي
            decimal total = cartItems.Sum(i => i.Quantity * i.PriceAtTime);

            // إنشاء الطلب
            var order = new Order
            {
                ClientId = clientId.Value,
                SupplierId = supplierId,
                CreatedAt = DateTime.Now,
                DeliveryAddress = model.DeliveryAddress,
                DeliveryDate = model.DeliveryDate.Value,
                TotalAmount = total,
                OrderStatus = "Pending"
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // إنشاء عناصر الطلب
            foreach (var item in cartItems)
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.OrderId,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.PriceAtTime
                };

                _context.OrderItems.Add(orderItem);
            }

            // حذف عناصر السلة الخاصة بهذا المورد فقط
            _context.CartItems.RemoveRange(cartItems);

            await _context.SaveChangesAsync();

            // تحويل لصفحة نجاح أو تفاصيل الطلب
            return RedirectToAction("OrderSuccess", new { orderId = order.OrderId });
        }
        public IActionResult OrderSuccess(int orderId)
        {
            ViewBag.OrderId = orderId;
            return View();
        }

    }
}
