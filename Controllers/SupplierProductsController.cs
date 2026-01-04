using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewPlatform.Models;
using NewPlatform.Models.ViewModels;

namespace NewPlatform.Controllers
{
    public class SupplierProductsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public SupplierProductsController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public IActionResult Categories()
        {
            int? supplierId = HttpContext.Session.GetInt32("SupplierId");
            if (supplierId == null)
                return RedirectToAction("Login", "Account");

            var categories = _context.Products
                .Where(p => p.SupplierId == supplierId)
                .Include(p => p.ProductImages)
                .GroupBy(p => p.ProductType)
                .Select(g => new CategoryVM
                {
                    Category = g.Key,
                    FirstProduct = g.FirstOrDefault()!
                })
                .ToList();

            return View(categories);
        }

        public IActionResult CategoryProducts(string type)
        {
            int? supplierId = HttpContext.Session.GetInt32("SupplierId");
            if (supplierId == null)
                return RedirectToAction("Login", "Account");

            var products = _context.Products
                .Where(p => p.SupplierId == supplierId && p.ProductType == type)
                .Include(p => p.ProductImages)
                .ToList();

            ViewBag.Category = type;

            return View(products);
        }

        // GET: Add Product Page
        public IActionResult Add()
        {
            return View();
        }

        // POST: Add Product
        [HttpPost]
        public IActionResult Add(Product model, List<IFormFile> images, int mainImageIndex)
        {
            int? supplierId = HttpContext.Session.GetInt32("SupplierId");
            if (supplierId == null)
                return RedirectToAction("Login", "Account");

            model.SupplierId = supplierId.Value;
            model.CreatedAt = DateTime.Now;

            _context.Products.Add(model);
            _context.SaveChanges();

            string folder = Path.Combine(_env.WebRootPath, "uploads", "products");
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            int index = 0;
            foreach (var img in images)
            {
                if (img != null && img.Length > 0)
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(img.FileName);
                    string filePath = Path.Combine(folder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        img.CopyTo(stream);
                    }

                    // تخزين اسم الملف فقط داخل قاعدة البيانات
                    ProductImage pimg = new ProductImage
                    {
                        ProductId = model.ProductId,
                        ImageUrl = fileName,
                        IsMain = (index == mainImageIndex),
                        SortOrder = index + 1,
                        UploadedAt = DateTime.Now
                    };

                    _context.ProductImages.Add(pimg);
                }

                index++;
            }

            _context.SaveChanges();

            return RedirectToAction("MyProducts");
        }

        // عرض قائمة منتجات المورد
        public IActionResult MyProducts()
        {
            int? supplierId = HttpContext.Session.GetInt32("SupplierId");
            if (supplierId == null)
                return RedirectToAction("Login", "Account");

            var products = _context.Products
                .Where(p => p.SupplierId == supplierId)
                .Include(p => p.ProductImages)
                .ToList();

            return View(products);
        }

        // GET: Edit Product
        public IActionResult Edit(int id)
        {
            var product = _context.Products
                .Include(p => p.ProductImages)
                .FirstOrDefault(p => p.ProductId == id);

            if (product == null) return NotFound();

            return View(product);
        }

        // POST: Edit Product
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Product model, List<IFormFile> newImages, int? mainImageIndex, List<int> deleteImageIds)
        {
            var product = _context.Products
                .Include(p => p.ProductImages)
                .FirstOrDefault(p => p.ProductId == model.ProductId);

            if (product == null) return NotFound();

            product.ProductName = model.ProductName;
            product.Description = model.Description;
            product.Price = model.Price;
            product.Stock = model.Stock;
            product.ProductType = model.ProductType;
            product.IsFeatured = model.IsFeatured;

            // حذف الصور المطلوبة
            if (deleteImageIds != null && deleteImageIds.Count > 0)
            {
                foreach (var imgId in deleteImageIds)
                {
                    var img = product.ProductImages.FirstOrDefault(x => x.ImageId == imgId);
                    if (img != null)
                    {
                        string filePath = Path.Combine(_env.WebRootPath, "uploads", "products", img.ImageUrl);
                        if (System.IO.File.Exists(filePath)) System.IO.File.Delete(filePath);

                        _context.ProductImages.Remove(img);
                    }
                }
            }

            // رفع صور جديدة إذا وجدت
            if (newImages != null && newImages.Count > 0)
            {
                string folder = Path.Combine(_env.WebRootPath, "uploads", "products");
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

                int index = product.ProductImages.Count;
                foreach (var img in newImages)
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(img.FileName);
                    string filePath = Path.Combine(folder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        img.CopyTo(stream);
                    }

                    product.ProductImages.Add(new ProductImage
                    {
                        ImageUrl = fileName,
                        IsMain = false,
                        SortOrder = index + 1,
                        UploadedAt = DateTime.Now
                    });

                    index++;
                }
            }

            // تعيين الصورة الرئيسية
            if (mainImageIndex != null)
            {
                for (int i = 0; i < product.ProductImages.Count; i++)
                {
                    product.ProductImages.ElementAt(i).IsMain = (i == mainImageIndex);
                }
            }

            _context.SaveChanges();
            return RedirectToAction("MyProducts");
        }

        // GET: حذف منتج
        public IActionResult Delete(int id)
        {
            var product = _context.Products
                .Include(p => p.ProductImages)
                .FirstOrDefault(p => p.ProductId == id);

            if (product == null) return NotFound();

            foreach (var img in product.ProductImages)
            {
                string filePath = Path.Combine(_env.WebRootPath, "uploads", "products", img.ImageUrl);
                if (System.IO.File.Exists(filePath)) System.IO.File.Delete(filePath);
            }

            _context.ProductImages.RemoveRange(product.ProductImages);
            _context.Products.Remove(product);
            _context.SaveChanges();

            return RedirectToAction("MyProducts");
        }
    }
}
