using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewPlatform.Models;
using NewPlatform.Models.ViewModels;

namespace NewPlatform.Controllers
{
    public class ClientController : Controller
    {

        private readonly AppDbContext _context;

        public ClientController(AppDbContext context)
        {
            _context = context;
        }
        
        public async Task<IActionResult> Index()
        {
            // جلب المنتجات المميزة مع الصور والمصنع
            var featuredProducts = await _context.Products
                .Where(p => p.IsFeatured)
                .Include(p => p.ProductImages)
                .Include(p => p.Manufacturer)
                .Select(p => new FeaturedProductViewModel
                {
                    Id = p.ProductId,
                    Name = p.ProductName,
                    Description = p.Description ?? "",
                    Price = p.Price,
                    MainImageUrl = p.ProductImages
    .Where(img => img.IsMain)
    .Select(img => img.ImageUrl)
    .FirstOrDefault() ?? p.ProductImages
                        .Select(img => img.ImageUrl)
                        .FirstOrDefault() ?? "/images/no-image.png",

                    AllImages = p.ProductImages.Select(img => img.ImageUrl!).ToList(),
                    ManufacturerName = p.Manufacturer.ManufacturerName,
                    ProductType = p.ProductType
                })
                .ToListAsync();

            // جلب الفئات مع صورة لكل فئة
            var categories = await _context.Products
                .Include(p => p.ProductImages)
                .GroupBy(p => p.ProductType)
                .Select(g => new CategoryViewModel
                {
                    Name = g.Key,
                    ImageUrl = g.SelectMany(p => p.ProductImages)
                                .Select(img => img.ImageUrl)
                                .FirstOrDefault() ?? "/images/default.jpg"
                })
                .ToListAsync();

            // دمج كل شيء في ViewModel واحد
            var viewModel = new HomeDashboardViewModel
            {
                FeaturedProducts = featuredProducts,
                Categories = categories
            };

            // تمرير بيانات الجلسة
            ViewBag.UserId = HttpContext.Session.GetInt32("UserId");
            ViewBag.UserType = HttpContext.Session.GetString("UserType");

            return View(viewModel);
        }



    }
}
