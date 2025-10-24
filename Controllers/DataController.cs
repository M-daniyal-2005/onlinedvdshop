using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShopDVD.Data;
using OnlineShopDVD.Models;

namespace OnlineShopDVD.Controllers
{
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class DataController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DataController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> AddMusicDVDs()
        {
            try
            {
                // Check if music DVDs already exist
                if (await _context.DVDs.AnyAsync(d => d.Id >= 9 && d.Id <= 12))
                {
                    return Json(new { success = true, message = "Music DVDs already exist" });
                }

                // Get comedy category (assuming it's ID 2)
                var comedyCategory = await _context.Categories.FirstOrDefaultAsync(c => c.Name == "Comedy");
                if (comedyCategory == null)
                {
                    return Json(new { success = false, message = "Comedy category not found" });
                }

                var musicDVDs = new List<DVD>
                {
                    new DVD
                    {
                        Title = "Midnights",
                        Director = "Taylor Swift",
                        Cast = "Taylor Swift",
                        CategoryId = comedyCategory.Id,
                        ReleaseYear = 2022,
                        Description = "Taylor Swift's tenth studio album featuring pop and electronic music.",
                        Price = 12.99m,
                        StockQuantity = 50,
                        ImageUrl = "/images/music/midnights.jpg",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    new DVD
                    {
                        Title = "30",
                        Director = "Adele",
                        Cast = "Adele",
                        CategoryId = comedyCategory.Id,
                        ReleaseYear = 2021,
                        Description = "Adele's fourth studio album featuring soul and pop music.",
                        Price = 14.99m,
                        StockQuantity = 45,
                        ImageUrl = "/images/music/30.jpg",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    new DVD
                    {
                        Title = "Renaissance",
                        Director = "Beyoncé",
                        Cast = "Beyoncé",
                        CategoryId = comedyCategory.Id,
                        ReleaseYear = 2022,
                        Description = "Beyoncé's seventh studio album featuring dance and electronic music.",
                        Price = 15.99m,
                        StockQuantity = 40,
                        ImageUrl = "/images/music/renaissance.jpg",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    new DVD
                    {
                        Title = "Her Loss",
                        Director = "Drake & 21 Savage",
                        Cast = "Drake, 21 Savage",
                        CategoryId = comedyCategory.Id,
                        ReleaseYear = 2022,
                        Description = "Collaborative album by Drake and 21 Savage featuring hip-hop and rap music.",
                        Price = 13.99m,
                        StockQuantity = 35,
                        ImageUrl = "/images/music/herloss.jpg",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    }
                };

                _context.DVDs.AddRange(musicDVDs);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Music DVDs added successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }
    }
}
