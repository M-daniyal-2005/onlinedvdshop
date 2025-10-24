using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShopDVD.Data;
using OnlineShopDVD.Models;
using OnlineShopDVD.Services;
using System.Diagnostics;

namespace OnlineShopDVD.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ICartService _cartService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ApplicationDbContext context, ICartService cartService, ILogger<HomeController> logger)
        {
            _context = context;
            _cartService = cartService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var featuredDVDs = await _context.DVDs
                .Include(d => d.Category)
                .Where(d => d.IsActive)
                .OrderByDescending(d => d.CreatedAt)
                .Take(6)
                .ToListAsync();

            var now = DateTime.UtcNow;
            var activePromotions = await _context.Promotions
                .Include(p => p.DVD)
                .Where(p => p.IsActive && p.StartDate <= now && p.EndDate >= now)
                .OrderBy(p => p.EndDate)
                .Take(5)
                .ToListAsync();

            ViewBag.Promotions = activePromotions;

            ViewBag.CartItemCount = _cartService.GetCartItemCount(HttpContext.Session);
            return View(featuredDVDs);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public async Task<IActionResult> Music()
        {
            ViewBag.CartItemCount = _cartService.GetCartItemCount(HttpContext.Session);
            
            // Get music DVDs (using comedy category for music)
            var musicCategory = await _context.Categories.FirstOrDefaultAsync(c => c.Name == "Comedy");
            var musicDVDs = new List<DVD>();
            
            if (musicCategory != null)
            {
                musicDVDs = await _context.DVDs
                    .Where(d => d.CategoryId == musicCategory.Id && d.IsActive)
                    .OrderByDescending(d => d.CreatedAt)
                    .Take(8)
                    .ToListAsync();
            }
            
            return View(musicDVDs);
        }

        public async Task<IActionResult> Games()
        {
            ViewBag.CartItemCount = _cartService.GetCartItemCount(HttpContext.Session);
            
            // Get game DVDs (using action and sci-fi categories for games)
            var actionCategory = await _context.Categories.FirstOrDefaultAsync(c => c.Name == "Action");
            var sciFiCategory = await _context.Categories.FirstOrDefaultAsync(c => c.Name == "Sci-Fi");
            
            var gameDVDs = new List<DVD>();
            
            if (actionCategory != null && sciFiCategory != null)
            {
                gameDVDs = await _context.DVDs
                    .Where(d => (d.CategoryId == actionCategory.Id || d.CategoryId == sciFiCategory.Id) && d.IsActive)
                    .OrderByDescending(d => d.CreatedAt)
                    .Take(8)
                    .ToListAsync();
            }
            
            return View(gameDVDs);
        }

        public IActionResult Forum()
        {
            ViewBag.CartItemCount = _cartService.GetCartItemCount(HttpContext.Session);
            return View();
        }

        public async Task<IActionResult> Movies()
        {
            ViewBag.CartItemCount = _cartService.GetCartItemCount(HttpContext.Session);
            
            // Get movie DVDs (using action, sci-fi, drama categories for movies)
            var actionCategory = await _context.Categories.FirstOrDefaultAsync(c => c.Name == "Action");
            var sciFiCategory = await _context.Categories.FirstOrDefaultAsync(c => c.Name == "Sci-Fi");
            var dramaCategory = await _context.Categories.FirstOrDefaultAsync(c => c.Name == "Drama");
            
            var movieDVDs = new List<DVD>();
            
            if (actionCategory != null && sciFiCategory != null && dramaCategory != null)
            {
                movieDVDs = await _context.DVDs
                    .Where(d => (d.CategoryId == actionCategory.Id || d.CategoryId == sciFiCategory.Id || d.CategoryId == dramaCategory.Id) && d.IsActive)
                    .OrderByDescending(d => d.CreatedAt)
                    .Take(8)
                    .ToListAsync();
            }
            
            return View(movieDVDs);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
