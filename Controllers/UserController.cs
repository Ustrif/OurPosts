namespace OurPosts.Controllers;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using OurPosts.Models;
using OurPosts.Data;
using OurPosts.DTOs;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

// 1. [ApiController] ve [Route("api/[controller]")] kaldırıldı.
// 2. ControllerBase yerine Controller'dan miras alındı.
public class UserController : Controller
{
    private readonly AppDbContext _context;

    public UserController(AppDbContext context)
    {
        _context = context;
    }

    // --- KAYIT OLMA (REGISTER) İŞLEMLERİ ---

    // GET: /User/Register (Kayıt formunu ekrana getirir)
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    // POST: /User/Register (Kayıt formundan gelen veriyi işler)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(UserRegisterDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Kullanıcı adı veya e-posta kullanımda mı kontrolü
        if (await _context.Users.AnyAsync(u => u.Username == model.Username || u.Email == model.Email))
        {
            ModelState.AddModelError(string.Empty, "Bu kullanıcı adı veya e-posta adresi zaten kullanılıyor.");
            return View(model);
        }

        var newUser = new User
        {
            Username = model.Username,
            Email = model.Email,
            Password = model.Password // Şifre düz metin olarak veritabanına ekleniyor
        };

        _context.Users.Add(newUser);
        await _context.SaveChangesAsync();

        // Kayıt başarılıysa giriş sayfasına yönlendir
        return RedirectToAction("Login");
    }

    // --- GİRİŞ YAPMA (LOGIN) İŞLEMLERİ ---

    // GET: /User/Login (Giriş formunu ekrana getirir)
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    // POST: /User/Login (Giriş formundan gelen veriyi işler)
    [HttpPost]
    [ValidateAntiForgeryToken] // CSRF saldırılarına karşı güvenlik önlemi
    public async Task<IActionResult> Login(UserLoginDto model)
    {
        if (!ModelState.IsValid)
        {
            // Formda eksik bir alan varsa aynı sayfayı hatalarla birlikte geri döndür
            return View(model);
        }

        // Kullanıcıyı veritabanında bul (Şifre düz metin olarak kontrol ediliyor)
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == model.Username && u.Password == model.Password);

        if (user == null)
        {
            // Hata mesajını ModelState'e ekliyoruz ki View'daki asp-validation-summary'de görünsün
            ModelState.AddModelError(string.Empty, "Geçersiz kullanıcı adı veya şifre.");
            return View(model);
        }

        if (!user.IsActive)
        {
            ModelState.AddModelError(string.Empty, "Bu hesap pasife alınmış.");
            return View(model);
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), // ID'yi tutuyoruz
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role)
        };

        // 2. Bu hakları bir kimliğe bağla
        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        // 3. Kullanıcının tarayıcısına şifrelenmiş çerezi gönder (Giriş Yap)
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity));

        // Giriş başarılıysa anasayfaya (veya dashboarda) yönlendir
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public async Task<IActionResult> Logout()
    {
        // Çerezi siler ve oturumu kapatır
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login", "User");
    }
}