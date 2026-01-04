using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewPlatform.cartvm;
using NewPlatform.Models;

namespace NewPlatform.Controllers
{
    public class CartController : Controller
    {
        private readonly AppDbContext _context;

        public CartController(AppDbContext context)
        {
            _context = context;
        }

        // ============================================================
        // 🔹 دالة مساعدة لجلب ClientId من Session
        // ============================================================
        private int? GetClientId()
        {
            return HttpContext.Session.GetInt32("ClientId");
        }

        // ============================================================
        // 🔹 عرض السلة
        // ============================================================
        public async Task<IActionResult> Index()
        {
            var clientId = GetClientId();
            if (clientId == null)
                return RedirectToAction("Login", "Account");

            var cartItems = await _context.CartItems
                .Include(ci => ci.Product)
                    .ThenInclude(p => p.Supplier)
                .Include(ci => ci.Cart)
                .Where(ci => ci.Cart.ClientId == clientId)
                .ToListAsync();

            var grouped = cartItems
                .GroupBy(ci => ci.Product.Supplier)
                .Select(g => new SupplierCartGroupViewModel
                {
                    Supplier = g.Key,
                    Items = g.ToList()
                })
                .ToList();

            return View(grouped);
        }

        // ============================================================
        // 🔹 إضافة منتج للسلة (AJAX + كمية)
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> Add(int productId, int quantity = 1)
        {
            var clientId = GetClientId();
            if (clientId == null)
                return Unauthorized(); // مهم للـ Ajax

            if (quantity < 1)
                quantity = 1;

            var product = await _context.Products.FindAsync(productId);
            if (product == null)
                return NotFound();

            // 🔹 الحصول على السلة أو إنشاؤها
            var cart = await _context.Carts
                .FirstOrDefaultAsync(c => c.ClientId == clientId);

            if (cart == null)
            {
                cart = new Cart
                {
                    ClientId = clientId.Value,
                    CreatedAt = DateTime.Now
                };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            // 🔹 التحقق إذا المنتج موجود في السلة
            var item = await _context.CartItems
                .FirstOrDefaultAsync(ci =>
                    ci.CartId == cart.CartId &&
                    ci.ProductId == productId);

            if (item == null)
            {
                _context.CartItems.Add(new CartItem
                {
                    CartId = cart.CartId,
                    ProductId = productId,
                    Quantity = quantity,
                    PriceAtTime = product.Price
                });
            }
            else
            {
                item.Quantity += quantity;
            }

            await _context.SaveChangesAsync();
            return Ok();
        }

        // ============================================================
        // 🔹 تحديث كمية المنتج داخل السلة (AJAX)
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int cartItemId, int quantity)
        {
            if (quantity < 1)
                return BadRequest();

            var item = await _context.CartItems
                .Include(i => i.Cart)
                .FirstOrDefaultAsync(i => i.CartItemId == cartItemId);

            if (item == null)
                return NotFound();

            // 🔹 التأكد أن العنصر يخص نفس العميل
            if (item.Cart.ClientId != GetClientId())
                return Unauthorized();

            item.Quantity = quantity;
            await _context.SaveChangesAsync();

            return Ok();
        }

        // ============================================================
        // 🔹 حذف عنصر من السلة (AJAX)
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> Remove(int cartItemId)
        {
            var item = await _context.CartItems
                .Include(i => i.Cart)
                .FirstOrDefaultAsync(i => i.CartItemId == cartItemId);

            if (item == null)
                return NotFound();

            if (item.Cart.ClientId != GetClientId())
                return Unauthorized();

            _context.CartItems.Remove(item);
            await _context.SaveChangesAsync();

            return Ok();
        }

        // ============================================================
        // 🔹 تفريغ السلة بالكامل (AJAX)
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> Clear()
        {
            var clientId = GetClientId();
            if (clientId == null)
                return Unauthorized();

            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.ClientId == clientId);

            if (cart != null)
            {
                _context.CartItems.RemoveRange(cart.CartItems);
                await _context.SaveChangesAsync();
            }

            return Ok();
        }
    }
}
