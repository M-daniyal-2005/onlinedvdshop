using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShopDVD.Data;
using OnlineShopDVD.Models;

namespace OnlineShopDVD.Controllers
{
	[Authorize]
	public class CollectionController : Controller
	{
		private readonly ApplicationDbContext _context;
		private readonly UserManager<ApplicationUser> _userManager;

		public CollectionController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
		{
			_context = context;
			_userManager = userManager;
		}

		public async Task<IActionResult> Index()
		{
			var userId = _userManager.GetUserId(User)!;
			var items = await _context.CollectionItems
				.Where(c => c.UserId == userId)
				.Include(c => c.DVD)
				.OrderByDescending(c => c.AddedAt)
				.ToListAsync();
			return View(items);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Add(int dvdId)
		{
			var userId = _userManager.GetUserId(User)!;
			if (!_context.CollectionItems.Any(c => c.UserId == userId && c.DVDId == dvdId))
			{
				_context.CollectionItems.Add(new CollectionItem { UserId = userId, DVDId = dvdId });
				await _context.SaveChangesAsync();
			}
			return RedirectToAction("Details", "DVD", new { id = dvdId });
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Remove(int id)
		{
			var userId = _userManager.GetUserId(User)!;
			var item = await _context.CollectionItems.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
			if (item != null)
			{
				_context.CollectionItems.Remove(item);
				await _context.SaveChangesAsync();
			}
			return RedirectToAction(nameof(Index));
		}
	}
}


