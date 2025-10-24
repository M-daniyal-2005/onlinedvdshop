using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShopDVD.Data;
using OnlineShopDVD.Models;

namespace OnlineShopDVD.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? searchString, string? sortOrder)
        {
            var categories = _context.Categories.AsQueryable();

            // Search functionality
            if (!string.IsNullOrEmpty(searchString))
            {
                categories = categories.Where(c => 
                    c.Name.Contains(searchString) || 
                    c.Description.Contains(searchString));
            }

            // Sorting
            categories = sortOrder switch
            {
                "name_desc" => categories.OrderByDescending(c => c.Name),
                "date" => categories.OrderBy(c => c.CreatedAt),
                "date_desc" => categories.OrderByDescending(c => c.CreatedAt),
                "active" => categories.OrderBy(c => c.IsActive),
                "active_desc" => categories.OrderByDescending(c => c.IsActive),
                _ => categories.OrderBy(c => c.Name)
            };

            var categoryList = await categories.ToListAsync();

            ViewBag.SearchString = searchString;
            ViewBag.SortOrder = sortOrder;

            return View(categoryList);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Categories
                .FirstOrDefaultAsync(m => m.Id == id);

            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category)
        {
            if (ModelState.IsValid)
            {
                category.CreatedAt = DateTime.UtcNow;
                _context.Add(category);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Category category)
        {
            if (id != category.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(category);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CategoryExists(category.Id))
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
            return View(category);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Categories
                .FirstOrDefaultAsync(m => m.Id == id);

            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category != null)
            {
                category.IsActive = false;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BulkUpdateStatus(List<int> categoryIds, bool isActive)
        {
            if (categoryIds != null && categoryIds.Any())
            {
                var categories = await _context.Categories
                    .Where(c => categoryIds.Contains(c.Id))
                    .ToListAsync();

                foreach (var category in categories)
                {
                    category.IsActive = isActive;
                }

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"{categories.Count} categories {(isActive ? "activated" : "deactivated")} successfully";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BulkDelete(List<int> categoryIds)
        {
            if (categoryIds != null && categoryIds.Any())
            {
                var categories = await _context.Categories
                    .Where(c => categoryIds.Contains(c.Id))
                    .ToListAsync();

                foreach (var category in categories)
                {
                    category.IsActive = false;
                }

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"{categories.Count} categories deleted successfully";
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Statistics()
        {
            var stats = new
            {
                TotalCategories = await _context.Categories.CountAsync(),
                ActiveCategories = await _context.Categories.CountAsync(c => c.IsActive),
                InactiveCategories = await _context.Categories.CountAsync(c => !c.IsActive),
                CategoriesWithDVDs = await _context.Categories
                    .Where(c => c.IsActive && _context.DVDs.Any(d => d.CategoryId == c.Id && d.IsActive))
                    .CountAsync(),
                CategoriesAddedThisMonth = await _context.Categories
                    .CountAsync(c => c.CreatedAt.Month == DateTime.Now.Month && c.CreatedAt.Year == DateTime.Now.Year)
            };

            return View(stats);
        }

        private bool CategoryExists(int id)
        {
            return _context.Categories.Any(e => e.Id == id);
        }
    }
}
