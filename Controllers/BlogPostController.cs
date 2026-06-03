namespace OurPosts.Controllers;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using OurPosts.Data;
using OurPosts.Models;
using OurPosts.DTOs;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

public class BlogPostController : Controller
{
    private readonly AppDbContext _context;

    public BlogPostController(AppDbContext context)
    {
        _context = context;
    }

    // --- 1. HERKESE AÇIK YAZILARI LİSTELEME (Ana Akış) ---
    // GET: /BlogPost
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        // Sadece IsPrivate == false olan yazıları, en yeniden eskiye doğru listeler
        // Include(b => b.User) ile yazının yazarının (Username) bilgilerini de SQL'den çekiyoruz
        var posts = await _context.BlogPosts
            .Include(b => b.User)
            .Where(b => b.IsPrivate == false)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

        return View(posts);
    }

    // --- 2. YAZI DETAYINI GÖSTERME ---
    // GET: /BlogPost/Details/5
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var post = await _context.BlogPosts
            .Include(b => b.User)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (post == null)
        {
            return NotFound("Yazı bulunamadı.");
        }

        int currentUserId = 0;
        if (User.Identity.IsAuthenticated)
        {
            currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        }

        if (post.IsPrivate && post.UserId != currentUserId)
        {
            return Unauthorized("Bu yazıyı görüntüleme yetkiniz yok.");
        }

        return View(post);
    }

    // --- 3. YENİ YAZI EKLEME (Formu Getir) ---
    // GET: /BlogPost/Create
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // --- 4. YENİ YAZI EKLEME (Formu Kaydet) ---
    // POST: /BlogPost/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Create(BlogPostCreateDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        int loggedInUserId = int.Parse(userIdString);

        var newPost = new BlogPost
        {
            Title = model.Title,
            Content = model.Content,
            IsPrivate = model.IsPrivate,
            CreatedAt = DateTime.UtcNow,
            UserId = loggedInUserId
        };

        _context.BlogPosts.Add(newPost);
        await _context.SaveChangesAsync();

        // Yazı eklendikten sonra ana akışa (Index) yönlendir
        return RedirectToAction("Index");
    }

    // --- KENDİ YAZILARIMI LİSTELEME ---
    // GET: /BlogPost/MyPosts
    [HttpGet]
    [Authorize] // Sadece giriş yapanlar erişebilir
    public async Task<IActionResult> MyPosts()
    {
        // Çerezden mevcut kullanıcının ID'sini al
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        int currentUserId = int.Parse(userIdString);

        // Veritabanından sadece bu kullanıcıya ait yazıları (en yeniden eskiye) getir
        var myPosts = await _context.BlogPosts
            .Where(b => b.UserId == currentUserId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

        return View(myPosts);
    }
}