using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShopDVD.Data;
using OnlineShopDVD.Models;

namespace OnlineShopDVD.Controllers
{
	[Authorize(Policy = "ManageContent")]
	public class AdvertisementController : Controller
	{
		private readonly ApplicationDbContext _context;

		public AdvertisementController(ApplicationDbContext context)
		{
			_context = context;
		}

		[AllowAnonymous]
		public async Task<IActionResult> Active(string placement = "Homepage")
		{
			var now = DateTime.UtcNow;
			var ads = await _context.Advertisements
				.Where(a => a.IsActive && a.Placement == placement && (a.EndDate == null || a.EndDate >= now) && a.StartDate <= now)
				.OrderByDescending(a => a.StartDate)
				.ToListAsync();
			return View(ads);
		}

		public async Task<IActionResult> Index()
		{
			var list = await _context.Advertisements.OrderByDescending(a => a.StartDate).ToListAsync();
			return View(list);
		}

		public IActionResult Create()
		{
			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(Advertisement model, IFormFile? image)
		{
			if (!ModelState.IsValid) return View(model);
			if (image != null && image.Length > 0)
			{
				var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "ads");
				Directory.CreateDirectory(uploadsDir);
				var fileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
				var filePath = Path.Combine(uploadsDir, fileName);
				using (var stream = new FileStream(filePath, FileMode.Create))
				{
					await image.CopyToAsync(stream);
				}
				model.ImageUrl = "/uploads/ads/" + fileName;
			}
			_context.Add(model);
			await _context.SaveChangesAsync();
			return RedirectToAction(nameof(Index));
		}

		public async Task<IActionResult> Edit(int id)
		{
			var ad = await _context.Advertisements.FindAsync(id);
			if (ad == null) return NotFound();
			return View(ad);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(int id, Advertisement model, IFormFile? image)
		{
			if (id != model.Id) return BadRequest();
			if (!ModelState.IsValid) return View(model);
			var ad = await _context.Advertisements.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
			if (ad == null) return NotFound();
			if (image != null && image.Length > 0)
			{
				var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "ads");
				Directory.CreateDirectory(uploadsDir);
				var fileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
				var filePath = Path.Combine(uploadsDir, fileName);
				using (var stream = new FileStream(filePath, FileMode.Create))
				{
					await image.CopyToAsync(stream);
				}
				model.ImageUrl = "/uploads/ads/" + fileName;
			}
			_context.Update(model);
			await _context.SaveChangesAsync();
			return RedirectToAction(nameof(Index));
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Delete(int id)
		{
			var ad = await _context.Advertisements.FindAsync(id);
			if (ad == null) return NotFound();
			_context.Remove(ad);
			await _context.SaveChangesAsync();
			return RedirectToAction(nameof(Index));
		}
	}
}
