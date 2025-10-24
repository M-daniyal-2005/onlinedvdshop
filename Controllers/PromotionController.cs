using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShopDVD.Data;
using OnlineShopDVD.Models;

namespace OnlineShopDVD.Controllers
{
	[Authorize(Policy = "ManageContent")]
	public class PromotionController : Controller
	{
		private readonly ApplicationDbContext _context;

		public PromotionController(ApplicationDbContext context)
		{
			_context = context;
		}

		[AllowAnonymous]
		public async Task<IActionResult> Active()
		{
			var now = DateTime.UtcNow;
			var promotions = await _context.Promotions
				.Where(p => p.IsActive && p.StartDate <= now && p.EndDate >= now)
				.Include(p => p.DVD)
				.OrderBy(p => p.EndDate)
				.ToListAsync();
			return View(promotions);
		}

		public async Task<IActionResult> Index()
		{
			var list = await _context.Promotions.Include(p => p.DVD).OrderByDescending(p => p.StartDate).ToListAsync();
			return View(list);
		}

		public IActionResult Create()
		{
			ViewBag.DVDs = _context.DVDs.OrderBy(d => d.Title).ToList();
			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(Promotion model)
		{
			if (!ModelState.IsValid)
			{
				ViewBag.DVDs = _context.DVDs.OrderBy(d => d.Title).ToList();
				return View(model);
			}
			_context.Promotions.Add(model);
			await _context.SaveChangesAsync();
			return RedirectToAction(nameof(Index));
		}

		public async Task<IActionResult> Edit(int id)
		{
			var promo = await _context.Promotions.FindAsync(id);
			if (promo == null) return NotFound();
			ViewBag.DVDs = _context.DVDs.OrderBy(d => d.Title).ToList();
			return View(promo);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(int id, Promotion model)
		{
			if (id != model.Id) return BadRequest();
			if (!ModelState.IsValid)
			{
				ViewBag.DVDs = _context.DVDs.OrderBy(d => d.Title).ToList();
				return View(model);
			}
			_context.Update(model);
			await _context.SaveChangesAsync();
			return RedirectToAction(nameof(Index));
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Delete(int id)
		{
			var promo = await _context.Promotions.FindAsync(id);
			if (promo == null) return NotFound();
			_context.Promotions.Remove(promo);
			await _context.SaveChangesAsync();
			return RedirectToAction(nameof(Index));
		}
	}
}


