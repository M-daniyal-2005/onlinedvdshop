using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShopDVD.Data;
using OnlineShopDVD.Models;
using OnlineShopDVD.Services;
using Microsoft.AspNetCore.Identity;

namespace OnlineShopDVD.Controllers
{
    public class DVDController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ICartService _cartService;
        private readonly UserManager<ApplicationUser> _userManager;

        public DVDController(ApplicationDbContext context, ICartService cartService, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _cartService = cartService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(int? categoryId, string? searchString)
        {
            var dvds = _context.DVDs
                .Include(d => d.Category)
                .Where(d => d.IsActive)
                .AsQueryable();

            if (categoryId.HasValue)
            {
                dvds = dvds.Where(d => d.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrEmpty(searchString))
            {
                dvds = dvds.Where(d => d.Title.Contains(searchString) || 
                                      d.Director!.Contains(searchString) ||
                                      d.Description!.Contains(searchString));
            }

            var categories = await _context.Categories
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .ToListAsync();

            ViewBag.Categories = categories;
            ViewBag.CurrentCategoryId = categoryId;
            ViewBag.SearchString = searchString;
            ViewBag.CartItemCount = _cartService.GetCartItemCount(HttpContext.Session);

            return View(await dvds.OrderBy(d => d.Title).ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dvd = await _context.DVDs
                .Include(d => d.Category)
                .FirstOrDefaultAsync(m => m.Id == id && m.IsActive);

            if (dvd == null)
            {
                return NotFound();
            }

            var reviews = await _context.Reviews.Include(r => r.User)
                .Where(r => r.DVDId == dvd.Id && r.IsApproved)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            var preview = await _context.MediaAssets
                .Where(m => m.DVDId == dvd.Id && m.IsPreview)
                .OrderByDescending(m => m.CreatedAt)
                .FirstOrDefaultAsync();

            ViewBag.Reviews = reviews;
            ViewBag.Preview = preview;
            ViewBag.CartItemCount = _cartService.GetCartItemCount(HttpContext.Session);
            return View(dvd);
        }

        [HttpPost]
        public IActionResult AddToCart(int dvdId, int quantity = 1)
        {
            _cartService.AddToCart(HttpContext.Session, dvdId, quantity);
            TempData["Message"] = "Item added to cart successfully!";
            return RedirectToAction("Details", new { id = dvdId });
        }
    }
}
