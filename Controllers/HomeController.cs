using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Angola_Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Angola_Web.Data;
using Microsoft.AspNetCore.Authorization; // 1. BU ŞART!

namespace Angola_Web.Controllers;

[Authorize] // 2. KİLİT BURAYA TAKILDI! Artık giriş yapmayan Anasayfayı göremez.
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly ApplicationDbContext _context;

    public HomeController(ILogger<HomeController> logger, 
                          RoleManager<IdentityRole> roleManager, 
                          UserManager<IdentityUser> userManager,
                          ApplicationDbContext context)
    {
        _logger = logger;
        _roleManager = roleManager;
        _userManager = userManager;
        _context = context;
    }

    // Bu sayfa artık sadece giriş yapanlara açılır
    public async Task<IActionResult> Index()
    {
        var sliderlar = await _context.Sliderlar.ToListAsync();
        return View(sliderlar);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    // Admin Yapma Kodu
    public async Task<IActionResult> AdminYap()
    {
        if (!await _roleManager.RoleExistsAsync("Admin"))
            await _roleManager.CreateAsync(new IdentityRole("Admin"));

        var user = await _userManager.GetUserAsync(User);

        if (user != null)
        {
            await _userManager.AddToRoleAsync(user, "Admin");
            return Content($"BAŞARILI! {user.UserName} kullanıcısı artık ADMİN oldu. Çıkış yapıp tekrar girmene gerek yok, sayfayı yenilemen yeterli.");
        }

        return Content("HATA: Önce giriş yapmalısın!");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}