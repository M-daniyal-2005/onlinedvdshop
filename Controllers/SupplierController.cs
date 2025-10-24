using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShopDVD.Data;
using OnlineShopDVD.Models;

namespace OnlineShopDVD.Controllers
{
	[Authorize(Policy = "ManageCatalog")]
	public class SupplierController : Controller
	{
		private readonly ApplicationDbContext _context;

		public SupplierController(ApplicationDbContext context)
		{
			_context = context;
		}

		public async Task<IActionResult> Index()
		{
			return View(await _context.Suppliers.OrderBy(s => s.Name).ToListAsync());
		}

		public IActionResult Create()
		{
			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(Supplier model)
		{
			if (!ModelState.IsValid) return View(model);
			_context.Suppliers.Add(model);
			await _context.SaveChangesAsync();
			return RedirectToAction(nameof(Index));
		}

		public async Task<IActionResult> Edit(int id)
		{
			var supplier = await _context.Suppliers.FindAsync(id);
			if (supplier == null) return NotFound();
			return View(supplier);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(int id, Supplier model)
		{
			if (id != model.Id) return BadRequest();
			if (!ModelState.IsValid) return View(model);
			_context.Update(model);
			await _context.SaveChangesAsync();
			return RedirectToAction(nameof(Index));
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Delete(int id)
		{
			var supplier = await _context.Suppliers.FindAsync(id);
			if (supplier == null) return NotFound();
			_context.Suppliers.Remove(supplier);
			await _context.SaveChangesAsync();
			return RedirectToAction(nameof(Index));
		}
	}
}


