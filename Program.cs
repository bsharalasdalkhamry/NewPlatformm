using Microsoft.EntityFrameworkCore;
using NewPlatform.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//  ›⁄Ì· Ã·”«  Session „⁄ ≈⁄œ«œ«  √„‰… Ê„—‰… √À‰«¡ «· ÿÊÌ—
builder.Services.AddSession(options =>
{
    options.Cookie.HttpOnly = true;

    // √À‰«¡ «· ÿÊÌ— ⁄·Ï localhost Ì”„Õ »≈—”«· «·ﬂÊﬂÌ“ ⁄·Ï HTTP
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? Microsoft.AspNetCore.Http.CookieSecurePolicy.SameAsRequest
        : Microsoft.AspNetCore.Http.CookieSecurePolicy.Always;

    options.Cookie.SameSite = Microsoft.AspNetCore.Http.SameSiteMode.Lax;
});

// ≈÷«›… DbContext „⁄ «·« ’«· »ﬁ«⁄œ… «·»Ì«‰« 
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// «· √ﬂœ „‰ ÊÃÊœ „Ã·œ Õ›Ÿ «·’Ê— œ«Œ· wwwroot
var imagesFolder = Path.Combine(app.Environment.WebRootPath, "uploads", "products");
if (!Directory.Exists(imagesFolder))
{
    Directory.CreateDirectory(imagesFolder);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

//  ›⁄Ì· Session
app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=ClientDash}/{action=Index}/{id?}");

app.Run();
