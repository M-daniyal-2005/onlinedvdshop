using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShopDVD.Data;

namespace OnlineShopDVD.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,SuperAdmin,Moderator")]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var currentMonth = DateTime.Now.Month;
                var currentYear = DateTime.Now.Year;
                var lastMonth = currentMonth == 1 ? 12 : currentMonth - 1;
                var lastMonthYear = currentMonth == 1 ? currentYear - 1 : currentYear;

                var stats = new
                {
                    // Order Statistics
                    TotalOrders = await _context.Orders.CountAsync(),
                    PendingOrders = await _context.Orders.CountAsync(o => o.Status == "Pending"),
                    ProcessingOrders = await _context.Orders.CountAsync(o => o.Status == "Processing"),
                    ShippedOrders = await _context.Orders.CountAsync(o => o.Status == "Shipped"),
                    DeliveredOrders = await _context.Orders.CountAsync(o => o.Status == "Delivered"),
                    CancelledOrders = await _context.Orders.CountAsync(o => o.Status == "Cancelled"),
                    
                    // Revenue Statistics
                    TotalRevenue = await _context.Orders.Where(o => o.Status == "Delivered").SumAsync(o => o.TotalAmount),
                    ThisMonthRevenue = await _context.Orders
                        .Where(o => o.Status == "Delivered" && o.OrderDate.Month == currentMonth && o.OrderDate.Year == currentYear)
                        .SumAsync(o => o.TotalAmount),
                    LastMonthRevenue = await _context.Orders
                        .Where(o => o.Status == "Delivered" && o.OrderDate.Month == lastMonth && o.OrderDate.Year == lastMonthYear)
                        .SumAsync(o => o.TotalAmount),
                    AverageOrderValue = 0m, // Simplified for now
                    
                    // Product Statistics
                    TotalDVDs = await _context.DVDs.CountAsync(d => d.IsActive),
                    TotalCategories = await _context.Categories.CountAsync(c => c.IsActive),
                    LowStockDVDs = await _context.DVDs.CountAsync(d => d.IsActive && d.StockQuantity <= 10),
                    OutOfStockDVDs = await _context.DVDs.CountAsync(d => d.IsActive && d.StockQuantity == 0),
                    TotalStockValue = await _context.DVDs.Where(d => d.IsActive).SumAsync(d => d.Price * d.StockQuantity),
                    
                    // User Statistics
                    TotalUsers = await _context.Users.CountAsync(),
                    ActiveUsers = await _context.Users.CountAsync(u => u.EmailConfirmed),
                    NewUsersThisMonth = await _context.Users
                        .CountAsync(u => u.CreatedAt.Month == currentMonth && u.CreatedAt.Year == currentYear),
                    
                    // Recent Activity - Simplified
                    RecentOrders = new List<object>(),
                    RecentDVDs = await _context.DVDs
                        .Include(d => d.Category)
                        .Where(d => d.IsActive)
                        .OrderByDescending(d => d.CreatedAt)
                        .Take(5)
                        .ToListAsync(),
                    TopSellingDVDs = new List<object>(),
                    
                    // Monthly Trends
                    OrdersThisMonth = await _context.Orders
                        .CountAsync(o => o.OrderDate.Month == currentMonth && o.OrderDate.Year == currentYear),
                    OrdersLastMonth = await _context.Orders
                        .CountAsync(o => o.OrderDate.Month == lastMonth && o.OrderDate.Year == lastMonthYear),
                    DVDsAddedThisMonth = await _context.DVDs
                        .CountAsync(d => d.CreatedAt.Month == currentMonth && d.CreatedAt.Year == currentYear)
                };

                return View(stats);
            }
            catch (Exception)
            {
                // Fallback to basic stats if there are any issues
                var basicStats = new
                {
                    TotalOrders = 0,
                    PendingOrders = 0,
                    ProcessingOrders = 0,
                    ShippedOrders = 0,
                    DeliveredOrders = 0,
                    CancelledOrders = 0,
                    TotalRevenue = 0m,
                    ThisMonthRevenue = 0m,
                    LastMonthRevenue = 0m,
                    AverageOrderValue = 0m,
                    TotalDVDs = 0,
                    TotalCategories = 0,
                    LowStockDVDs = 0,
                    OutOfStockDVDs = 0,
                    TotalStockValue = 0m,
                    TotalUsers = 0,
                    ActiveUsers = 0,
                    NewUsersThisMonth = 0,
                    RecentOrders = new List<object>(),
                    RecentDVDs = new List<object>(),
                    TopSellingDVDs = new List<object>(),
                    OrdersThisMonth = 0,
                    OrdersLastMonth = 0,
                    DVDsAddedThisMonth = 0
                };

                return View(basicStats);
            }
        }
    }
}
