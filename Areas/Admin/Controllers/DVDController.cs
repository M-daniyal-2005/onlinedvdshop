using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShopDVD.Data;
using OnlineShopDVD.Models;

namespace OnlineShopDVD.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DVDController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public DVDController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> Index(string? searchString, int? categoryFilter, string? sortOrder)
        {
            var dvds = _context.DVDs
                .Include(d => d.Category)
                .AsQueryable();

            // Search functionality
            if (!string.IsNullOrEmpty(searchString))
            {
                dvds = dvds.Where(d => 
                    d.Title.Contains(searchString) || 
                    d.Director.Contains(searchString) ||
                    d.Cast.Contains(searchString) ||
                    d.Description.Contains(searchString));
            }

            // Category filter
            if (categoryFilter.HasValue)
            {
                dvds = dvds.Where(d => d.CategoryId == categoryFilter.Value);
            }

            // Sorting
            dvds = sortOrder switch
            {
                "title_desc" => dvds.OrderByDescending(d => d.Title),
                "price" => dvds.OrderBy(d => d.Price),
                "price_desc" => dvds.OrderByDescending(d => d.Price),
                "stock" => dvds.OrderBy(d => d.StockQuantity),
                "stock_desc" => dvds.OrderByDescending(d => d.StockQuantity),
                "date" => dvds.OrderBy(d => d.CreatedAt),
                "date_desc" => dvds.OrderByDescending(d => d.CreatedAt),
                _ => dvds.OrderBy(d => d.Title)
            };

            var dvdList = await dvds.ToListAsync();

            ViewBag.SearchString = searchString;
            ViewBag.CategoryFilter = categoryFilter;
            ViewBag.SortOrder = sortOrder;
            ViewBag.Categories = await _context.Categories
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .ToListAsync();

            return View(dvdList);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dvd = await _context.DVDs
                .Include(d => d.Category)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (dvd == null)
            {
                return NotFound();
            }

            return View(dvd);
        }

        public async Task<IActionResult> Create()
        {
            ViewData["CategoryId"] = await _context.Categories
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DVD dvd, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                    var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", fileName);
                    
                    Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
                    
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }
                    
                    dvd.ImageUrl = "/images/" + fileName;
                }

                dvd.CreatedAt = DateTime.UtcNow;
                _context.Add(dvd);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["CategoryId"] = await _context.Categories
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .ToListAsync();
            return View(dvd);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dvd = await _context.DVDs.FindAsync(id);
            if (dvd == null)
            {
                return NotFound();
            }

            ViewData["CategoryId"] = await _context.Categories
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .ToListAsync();
            return View(dvd);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DVD dvd, IFormFile? imageFile)
        {
            if (id != dvd.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                        var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", fileName);
                        
                        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
                        
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await imageFile.CopyToAsync(stream);
                        }
                        
                        dvd.ImageUrl = "/images/" + fileName;
                    }

                    dvd.UpdatedAt = DateTime.UtcNow;
                    _context.Update(dvd);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DVDExists(dvd.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["CategoryId"] = await _context.Categories
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .ToListAsync();
            return View(dvd);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dvd = await _context.DVDs
                .Include(d => d.Category)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (dvd == null)
            {
                return NotFound();
            }

            return View(dvd);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var dvd = await _context.DVDs.FindAsync(id);
            if (dvd != null)
            {
                dvd.IsActive = false;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BulkUpdateStatus(List<int> dvdIds, bool isActive)
        {
            if (dvdIds != null && dvdIds.Any())
            {
                var dvds = await _context.DVDs
                    .Where(d => dvdIds.Contains(d.Id))
                    .ToListAsync();

                foreach (var dvd in dvds)
                {
                    dvd.IsActive = isActive;
                    dvd.UpdatedAt = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"{dvds.Count} DVDs {(isActive ? "activated" : "deactivated")} successfully";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BulkDelete(List<int> dvdIds)
        {
            if (dvdIds != null && dvdIds.Any())
            {
                var dvds = await _context.DVDs
                    .Where(d => dvdIds.Contains(d.Id))
                    .ToListAsync();

                foreach (var dvd in dvds)
                {
                    dvd.IsActive = false;
                    dvd.UpdatedAt = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"{dvds.Count} DVDs deleted successfully";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BulkUpdatePrice(List<int> dvdIds, decimal newPrice)
        {
            if (dvdIds != null && dvdIds.Any() && newPrice > 0)
            {
                var dvds = await _context.DVDs
                    .Where(d => dvdIds.Contains(d.Id))
                    .ToListAsync();

                foreach (var dvd in dvds)
                {
                    dvd.Price = newPrice;
                    dvd.UpdatedAt = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Price updated for {dvds.Count} DVDs to ${newPrice:F2}";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BulkUpdateStock(List<int> dvdIds, int stockQuantity)
        {
            if (dvdIds != null && dvdIds.Any() && stockQuantity >= 0)
            {
                var dvds = await _context.DVDs
                    .Where(d => dvdIds.Contains(d.Id))
                    .ToListAsync();

                foreach (var dvd in dvds)
                {
                    dvd.StockQuantity = stockQuantity;
                    dvd.UpdatedAt = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Stock updated for {dvds.Count} DVDs to {stockQuantity}";
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> LowStock()
        {
            var lowStockDvds = await _context.DVDs
                .Include(d => d.Category)
                .Where(d => d.IsActive && d.StockQuantity <= 10)
                .OrderBy(d => d.StockQuantity)
                .ToListAsync();

            return View(lowStockDvds);
        }

        public async Task<IActionResult> Statistics()
        {
            var stats = new
            {
                TotalDVDs = await _context.DVDs.CountAsync(d => d.IsActive),
                TotalCategories = await _context.Categories.CountAsync(c => c.IsActive),
                LowStockDVDs = await _context.DVDs.CountAsync(d => d.IsActive && d.StockQuantity <= 10),
                OutOfStockDVDs = await _context.DVDs.CountAsync(d => d.IsActive && d.StockQuantity == 0),
                AveragePrice = await _context.DVDs.Where(d => d.IsActive).AverageAsync(d => d.Price),
                TotalStockValue = await _context.DVDs.Where(d => d.IsActive).SumAsync(d => d.Price * d.StockQuantity),
                DVDsAddedThisMonth = await _context.DVDs.CountAsync(d => d.CreatedAt.Month == DateTime.Now.Month && d.CreatedAt.Year == DateTime.Now.Year)
            };

            return View(stats);
        }

        private bool DVDExists(int id)
        {
            return _context.DVDs.Any(e => e.Id == id);
        }
    }
}
