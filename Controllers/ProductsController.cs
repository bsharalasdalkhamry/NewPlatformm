using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewPlatform.Models;

namespace NewPlatform.Controllers
{
    public class ProductsController : Controller
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        // Action التفاصيل
        public async Task<IActionResult> Details(int id)
        {
            var product = await _context.Products
                .Include(p => p.ProductImages)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
                return NotFound(); // أو يمكنك إعادة Redirect لصفحة رئيسية

            return View(product);
        }
    }
}
