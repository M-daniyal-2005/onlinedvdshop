using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShopDVD.Data;
using OnlineShopDVD.Models;
using OnlineShopDVD.Services;

namespace OnlineShopDVD.Controllers
{
    public class ReviewController : Controller
    {
        private readonly ICartService _cartService;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReviewController(ICartService cartService, ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _cartService = cartService;
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            ViewBag.CartItemCount = _cartService.GetCartItemCount(HttpContext.Session);
            var reviews = _context.Reviews
                .Include(r => r.DVD)
                .Include(r => r.User)
                .Where(r => r.IsApproved)
                .OrderByDescending(r => r.CreatedAt)
                .Take(50)
                .ToList();
            return View(reviews);
        }

        public async Task<IActionResult> Details(int id)
        {
            ViewBag.CartItemCount = _cartService.GetCartItemCount(HttpContext.Session);
            var review = await _context.Reviews
                .Include(r => r.DVD)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id);
            if (review == null) return NotFound();
            return View(review);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int dvdId, int rating, string? comment)
        {
            var dvd = await _context.DVDs.FindAsync(dvdId);
            if (dvd == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            if (userId == null) return Unauthorized();

            var review = new Review
            {
                DVDId = dvdId,
                UserId = userId,
                Rating = Math.Clamp(rating, 1, 5),
                Comment = comment,
                IsApproved = false
            };
            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();
            TempData["Message"] = "Review submitted for approval.";
            return RedirectToAction("Details", "DVD", new { id = dvdId });
        }

        [Authorize(Policy = "ModerateReviews")]
        public async Task<IActionResult> Pending()
        {
            var pending = await _context.Reviews
                .Include(r => r.DVD)
                .Include(r => r.User)
                .Where(r => !r.IsApproved)
                .OrderBy(r => r.CreatedAt)
                .ToListAsync();
            return View(pending);
        }

        [Authorize(Policy = "ModerateReviews")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null) return NotFound();
            review.IsApproved = true;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Pending));
        }

        [Authorize(Policy = "ModerateReviews")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null) return NotFound();
            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Pending));
        }
    }
}
