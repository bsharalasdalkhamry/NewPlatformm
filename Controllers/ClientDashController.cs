using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewPlatform.Models;
using NewPlatform.ViewMS;

namespace NewPlatform.Controllers
{
    public class ClientDashController : Controller
    {
        private readonly AppDbContext _context;

        public ClientDashController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // 🔹 الإعلانات (منتجات مميزة)
            var featuredProducts = await _context.Products
                .Include(p => p.ProductImages)
                .Where(p => p.IsFeatured)
                .Select(p => new FeaturedProductViewModel
                {
                    Id = p.ProductId,
                    Name = p.ProductName,
                    Price = p.Price,
                    ImageUrl =
                        p.ProductImages
                        .Where(i => i.IsMain)
                        .Select(i => "/uploads/products/" + i.ImageUrl.Replace("\\", "/"))
                        .FirstOrDefault() ?? "/images/no-image.png"
                })
                .ToListAsync();

            // 🔹 الفئات
            var categories = await _context.Products
                .Include(p => p.ProductImages)
                .GroupBy(p => p.ProductType)
                .Select(g => new CategoryViewModel
                {
                    Name = g.Key!,
                    ImageUrl = g.SelectMany(p => p.ProductImages)
                                .Select(img => "/uploads/products/" + img.ImageUrl.Replace("\\", "/"))
                                .FirstOrDefault() ?? "/images/default.jpg"
                })
                .ToListAsync();

            // 🔹 Counters
            var counters = new CountersViewModel
            {
                ProductsCount = await _context.Products.CountAsync(),
                OrdersCount = await _context.Orders.CountAsync(),
                SuppliersCount = await _context.Suppliers.CountAsync(),
                ClientsCount = await _context.Clients.CountAsync()
            };

            // 🔹 إعلان متحرك (كل المنتجات)
            var adsProducts = await _context.Products
                .Include(p => p.ProductImages)
                .Include(p => p.Supplier)   // مهم لجلب اسم المورد
                .Select(p => new ProductAdViewModel
                {
                    Id = p.ProductId,
                    Name = p.ProductName,
                    Price = p.Price,
                    SId= p.SupplierId,
                    SupplierName = p.Supplier!.CompanyName,
                    ImageUrl =
                        p.ProductImages
                         .Where(i => i.IsMain)
                         .Select(i => "/uploads/products/" + i.ImageUrl.Replace("\\", "/"))
                         .FirstOrDefault() ?? "/images/no-image.png"
                })
                .ToListAsync();






            // 🔹 الدمج النهائي
            var viewModel = new HomeDashboardViewModel
            {
                FeaturedProducts = featuredProducts,
                Categories = categories,
                Counters = counters,
                // SlidersByType = slidersByType,
                AdsProducts = adsProducts


            };

            return View(viewModel);
        }
    }
}
