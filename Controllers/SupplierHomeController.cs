using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewPlatform.Models;
using NewPlatform.ViewComponents;
using NewPlatform.ViewMS;

namespace NewPlatform.Controllers
{
    public class SupplierHomeController : Controller
    {
        private readonly AppDbContext _context;

        public SupplierHomeController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult SupplierDashboard()
        {
            return View();
        }
        public IActionResult Details(int id)
        {
            // 1️⃣ جلب بيانات المورد + المنتجات + الخلفية
            var supplier = _context.Suppliers
                .Where(s => s.SupplierId == id)
                .Select(s => new SupplierDetailsViewModel
                {
                    Id = s.SupplierId,
                    Name = s.CompanyName,
                    BackgroundImage = s.BackgroundImage ?? "\\uploads\\products\\f09f26f9 - 23bf - 4d6b - 92b1 - 7855aab65c2f.PNG", // إضافة الخلفية
                    Products = s.Products.Select(p => new ProductAdViewModel
                    {
                        Id = p.ProductId,
                        Name = p.ProductName,
                        Price = p.Price,
                        ImageUrl = p.ProductImages
                                     .Where(i => i.IsMain)
                                     .Select(i => "/uploads/products/" + i.ImageUrl.Replace("\\", "/"))
                                     .FirstOrDefault() ?? "/images/no-image.png"
                    }).ToList()
                })
                .FirstOrDefault();

            if (supplier == null)
                return NotFound();

            // 2️⃣ حساب التقييمات (خارج LINQ لتفادي الخطأ)
            var ratingsQuery = _context.Ratings
                .Where(r => r.ToUserId == id && r.RatingValue != null);

            supplier.RatingsCount = ratingsQuery.Count();
            supplier.AverageRating = supplier.RatingsCount > 0
                ? ratingsQuery.Average(r => r.RatingValue!.Value)
                : 0;

            return View(supplier);
        }


        /*  public IActionResult Details(int id)
          {
              var supplier = _context.Suppliers
                  .Where(s => s.SupplierId == id)
                  .Select(s => new SupplierDetailsViewModel
                  {
                      Id = s.SupplierId,
                      Name = s.CompanyName,
                      Products = s.Products.Select(p => new ProductAdViewModel
                      {
                          Id = p.ProductId,
                          Name = p.ProductName,
                          Price = p.Price,
                          ImageUrl =
                          p.ProductImages
                           .Where(i => i.IsMain)
                           .Select(i => "/uploads/products/" + i.ImageUrl.Replace("\\", "/"))
                           .FirstOrDefault() ?? "/images/no-image.png"
                      }).ToList()
                  })
                  .FirstOrDefault();

              if (supplier == null)
                  return NotFound();

              return View(supplier);
          }
      }


    }

       */
    }
}