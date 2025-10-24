using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShopDVD.Data;
using OnlineShopDVD.Models;

namespace OnlineShopDVD.Controllers
{
	[Authorize(Policy = "ManageInvoices")]
	public class PurchaseInvoiceController : Controller
	{
		private readonly ApplicationDbContext _context;

		public PurchaseInvoiceController(ApplicationDbContext context)
		{
			_context = context;
		}

		public async Task<IActionResult> Index()
		{
			var invoices = await _context.PurchaseInvoices
				.Include(i => i.Supplier)
				.Include(i => i.DVD)
				.OrderByDescending(i => i.PurchaseDate)
				.ToListAsync();
			return View(invoices);
		}

		public IActionResult Create()
		{
			ViewBag.Suppliers = _context.Suppliers.OrderBy(s => s.Name).ToList();
			ViewBag.DVDs = _context.DVDs.OrderBy(d => d.Title).ToList();
			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(PurchaseInvoice model)
		{
			if (!ModelState.IsValid)
			{
				ViewBag.Suppliers = _context.Suppliers.OrderBy(s => s.Name).ToList();
				ViewBag.DVDs = _context.DVDs.OrderBy(d => d.Title).ToList();
				return View(model);
			}
			_context.PurchaseInvoices.Add(model);
			await _context.SaveChangesAsync();
			return RedirectToAction(nameof(Index));
		}
	}
}


