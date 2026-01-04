using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewPlatform.Models;

namespace NewPlatform.Controllers
{
    public class ManufacturersByCategory : Controller
    {
        private readonly AppDbContext _context;

        public ManufacturersByCategory(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult MByCategor(string type)
        {
            var manufacturers = _context.Products
                .Where(p => p.ProductType == type)
                .Include(p => p.Manufacturer)
                .Select(p => p.Manufacturer)
                .Distinct()
                .ToList();

            return View(manufacturers);
        }
        public IActionResult ProductsByManufacturer(int id)
        {
            var products = _context.Products
                .Where(p => p.ManufacturerId == id)
                .Include(p => p.ProductImages)
                .ToList();

            return View(products);
        }



    }
}
