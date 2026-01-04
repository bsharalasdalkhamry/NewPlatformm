using Microsoft.AspNetCore.Mvc;
using NewPlatform.Models;
using NewPlatform.Services;
using System; // Required for Exception
using System.Linq; // Required for .Any() and .FirstOrDefault()

namespace NewPlatform.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // ===================== Register (GET) =====================
        public IActionResult Register()
        {
            return View();
        }

        // ===================== Register (POST) =====================
        [HttpPost]
        public IActionResult Register(User1 user)
        {
            if (!ModelState.IsValid)
                return View(user);



            // منع تكرار البريد
            if (_context.User1s.Any(u => u.Email == user.Email))
            {
                ModelState.AddModelError("", "البريد الإلكتروني موجود مسبقاً.");
                return View(user);
            }

            // تشفير كلمة السر
            user.PasswordHash = PasswordHasher.HashPassword(user.PasswordHash);

            user.IsActive = true;
            user.RegistrationDate = DateTime.Now;
            user.Phone = null;
            _context.User1s.Add(user);
            _context.SaveChanges();

            // ,إنشاء علاقة حسب النوع
            if (user.Usertype == "Client")
            {
                return RedirectToAction("CompleteClient", new { userId = user.UserId });
            }
            else if (user.Usertype == "Supplier")
            {
                return RedirectToAction("CompleteSupplier", new { userId = user.UserId });
            }

            _context.SaveChanges();
            return RedirectToAction("Login");

        }


        // GET
        public IActionResult CompleteClient(int userId)
        {
            ViewBag.UserId = userId;
            return View("CompleteClient");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveClientDetails(int userId, string address)
        {
            var clients = new Client
            {
                UserId = userId,
                Address = address,

            };
            _context.Clients.Add(clients);
            _context.SaveChanges();
            return RedirectToAction("Login", "Account");
            //  return RedirectToAction("Dashboard", "Client");
        }


        // GET
        public IActionResult CompleteSupplier(int userId)
        {
            ViewBag.UserId = userId;
            return View("CompleteSupplier");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveSupplierDetails(int userId, string companyName, string commercialLicense)
        {
            var supplier = new Supplier
            {
                UserId = userId,
                CompanyName = companyName,
                CommercialLicense = commercialLicense,


            };
            _context.Suppliers.Add(supplier);
            _context.SaveChanges();
            return RedirectToAction("Login", "Account");

            // return RedirectToAction("AcceptPolicy", "Home");
        }

        // ===================== Login (GET) =====================
        public IActionResult Login()
        {
            return View();
        }

        // ===================== Login (POST) =====================
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = _context.User1s.FirstOrDefault(x => x.Email == email);

            if (user == null)
            {
                ModelState.AddModelError("", "البريد الإلكتروني غير موجود.");
                return View();
            }

            // التحقق من كلمة السر
            if (!PasswordHasher.VerifyPassword(password, user.PasswordHash))
            {
                ModelState.AddModelError("", "كلمة السر غير صحيحة.");
                return View();
            }

            // حفظ الجلسة العامة
            HttpContext.Session.SetInt32("UserID", user.UserId);
            HttpContext.Session.SetString("UserType", user.Usertype);
            HttpContext.Session.SetString("FullName", user.FullName ?? "");

            // حفظ معرف العميل أو المورد إذا وجد
            if (user.Usertype == "Client")
            {
                var client = _context.Clients.FirstOrDefault(c => c.UserId == user.UserId);
                if (client != null)
                {
                    HttpContext.Session.SetInt32("ClientId", client.ClientId);
                }
            }

            if (user.Usertype == "Supplier")
            {
                var supplier = _context.Suppliers.FirstOrDefault(s => s.UserId == user.UserId);
                if (supplier != null)
                {
                    HttpContext.Session.SetInt32("SupplierId", supplier.SupplierId);
                }
            }

            // التوجيه حسب نوع المستخدم باستخدام if
            if (user.Usertype == "Client")
            {
                return RedirectToAction("Index", "Client");
            }
            else if (user.Usertype == "Supplier")
            {
                return RedirectToAction("SupplierDashboard", "SupplierHome");
            }
            else if (user.Usertype == "Admin")
            {
                return RedirectToAction("Index", "AdminDashboard");
            }
            else
            {
                return RedirectToAction("Login");
            }
        }



        // ===================== Logout =====================
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
        public IActionResult Profile()
        {
            int? userId = HttpContext.Session.GetInt32("UserID");

            if (userId == null)
                return RedirectToAction("Login");

            var user = _context.User1s.FirstOrDefault(u => u.UserId == userId);
            if (user == null)
                return RedirectToAction("Login");

            // جلب بيانات العميل أو المورد حسب النوع
            if (user.Usertype == "Client")
            {
                ViewBag.Client = _context.Clients.FirstOrDefault(c => c.UserId == user.UserId);
            }

            if (user.Usertype == "Supplier")
            {
                ViewBag.Supplier = _context.Suppliers.FirstOrDefault(s => s.UserId == user.UserId);
            }

            return View(user);
        }

        // ============================================================
        //      تحديث بيانات المستخدم الأساسية (اسم – ايميل – هاتف)
        // ============================================================
        [HttpPost]
        public IActionResult UpdateProfile(int userId, string fullName, string email, string phone)
        {
            var user = _context.User1s.FirstOrDefault(u => u.UserId == userId);
            if (user == null)
                return NotFound();

            // التحقق من عدم تكرار البريد الإلكتروني
            if (_context.User1s.Any(u => u.Email == email && u.UserId != userId))
            {
                TempData["Error"] = "البريد الإلكتروني مستخدم من قبل شخص آخر.";
                return RedirectToAction("Profile");
            }

            user.FullName = fullName;
            user.Email = email;
            user.Phone = phone;

            _context.SaveChanges();

            // تحديث الجلسة
            HttpContext.Session.SetString("FullName", user.FullName ?? "");

            TempData["Success"] = "تم تحديث البيانات بنجاح.";
            return RedirectToAction("Profile");
        }

        // ============================================================
        //                تحديث كلمة السر
        // ============================================================
        [HttpPost]
        public IActionResult ChangePassword(int userId, string oldPassword, string newPassword)
        {
            var user = _context.User1s.FirstOrDefault(u => u.UserId == userId);
            if (user == null)
                return NotFound();

            // تحقق من كلمة السر القديمة
            if (!PasswordHasher.VerifyPassword(oldPassword, user.PasswordHash))
            {
                TempData["Error"] = "كلمة السر القديمة غير صحيحة.";
                return RedirectToAction("Profile");
            }

            // تحديث كلمة السر
            user.PasswordHash = PasswordHasher.HashPassword(newPassword);
            _context.SaveChanges();

            TempData["Success"] = "تم تغيير كلمة السر بنجاح.";
            return RedirectToAction("Profile");
        }

        // ============================================================
        //                تحديث بيانات العميل (Client)
        // ============================================================
        [HttpPost]
        public IActionResult UpdateClientInfo(int clientId, string address)
        {
            var client = _context.Clients.FirstOrDefault(c => c.ClientId == clientId);
            if (client == null)
                return NotFound();

            client.Address = address;

            _context.SaveChanges();

            TempData["Success"] = "تم تحديث العنوان بنجاح.";
            return RedirectToAction("Profile");
        }

        // ============================================================
        //                تحديث بيانات المورد + رفع الخلفية (Supplier)
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> UpdateSupplierInfo(
            int supplierId,
            string companyName,
            string commercialLicense,
            IFormFile? BackgroundFile) // رفع الخلفية كاختياري
        {
            var supplier = _context.Suppliers.FirstOrDefault(s => s.SupplierId == supplierId);
            if (supplier == null)
                return NotFound();

            // تحديث بيانات الشركة
            supplier.CompanyName = companyName;
            supplier.CommercialLicense = commercialLicense;

            // رفع أو تحديث الخلفية إذا تم اختيار ملف
            if (BackgroundFile != null && BackgroundFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/supplier-backgrounds");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(BackgroundFile.FileName)}";
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await BackgroundFile.CopyToAsync(stream);
                }

                supplier.BackgroundImage = "/uploads/supplier-backgrounds/" + fileName;
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "تم تحديث بيانات الشركة والخلفية بنجاح.";
            return RedirectToAction("Profile");

        }
    }
}



