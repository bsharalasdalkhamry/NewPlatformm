using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewPlatform.Models;
using NewPlatform.ViewMS;

public class RatingController : Controller
{
    private readonly AppDbContext _context;

    public RatingController(AppDbContext context)
    {
        _context = context;
    }
    [HttpGet]
    public IActionResult Add(int orderId)
    {
        // المستخدم الحالي (العميل)
        var userId = HttpContext.Session.GetInt32("UserId");
        var userType = HttpContext.Session.GetString("UserType");

        if (userId == null || userType != "Client")
            return Unauthorized();

        // جلب الطلب
        var order = _context.Orders
            .Include(o => o.Supplier)
            .FirstOrDefault(o => o.OrderId == orderId && o.Client.UserId == userId);

        if (order == null)
            return NotFound();

        // منع التقييم المكرر
        bool alreadyRated = _context.Ratings.Any(r => r.OrderId == orderId);
        if (alreadyRated)
            return BadRequest("تم تقييم هذا الطلب مسبقًا");

        var model = new AddSupplierRatingViewModel
        {
            OrderId = order.OrderId,
            SupplierUserId = order.Supplier.UserId
        };

        return View(model);
    }
  
    
}