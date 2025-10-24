using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShopDVD.Data;
using System.Text;

namespace OnlineShopDVD.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,SuperAdmin,Moderator")]
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? statusFilter, string? searchString, DateTime? startDate, DateTime? endDate)
        {
            var orders = _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.DVD)
                .AsQueryable();

            // Status filter
            if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "All")
            {
                orders = orders.Where(o => o.Status == statusFilter);
            }

            // Search functionality
            if (!string.IsNullOrEmpty(searchString))
            {
                orders = orders.Where(o => 
                    o.User.FirstName.Contains(searchString) ||
                    o.User.LastName.Contains(searchString) ||
                    o.User.Email.Contains(searchString) ||
                    o.Id.ToString().Contains(searchString));
            }

            // Date range filter
            if (startDate.HasValue)
            {
                orders = orders.Where(o => o.OrderDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                orders = orders.Where(o => o.OrderDate <= endDate.Value.AddDays(1));
            }

            var orderList = await orders
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            ViewBag.StatusFilter = statusFilter;
            ViewBag.SearchString = searchString;
            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;
            ViewBag.AvailableStatuses = new List<string> { "All", "Pending", "Processing", "Shipped", "Delivered", "Cancelled" };

            return View(orderList);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.DVD)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                order.Status = status;
                await _context.SaveChangesAsync();
                
                TempData["SuccessMessage"] = $"Order #{id} status updated to {status}";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BulkUpdateStatus(List<int> orderIds, string status)
        {
            if (orderIds != null && orderIds.Any())
            {
                var orders = await _context.Orders
                    .Where(o => orderIds.Contains(o.Id))
                    .ToListAsync();

                foreach (var order in orders)
                {
                    order.Status = status;
                }

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"{orders.Count} orders updated to {status}";
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Export(string? statusFilter, DateTime? startDate, DateTime? endDate)
        {
            var orders = _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.DVD)
                .AsQueryable();

            // Apply same filters as Index
            if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "All")
            {
                orders = orders.Where(o => o.Status == statusFilter);
            }

            if (startDate.HasValue)
            {
                orders = orders.Where(o => o.OrderDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                orders = orders.Where(o => o.OrderDate <= endDate.Value.AddDays(1));
            }

            var orderList = await orders
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            var csv = new StringBuilder();
            csv.AppendLine("Order ID,Customer Name,Customer Email,Order Date,Status,Total Amount,Items");

            foreach (var order in orderList)
            {
                var items = string.Join("; ", order.OrderItems.Select(oi => $"{oi.DVD.Title} (Qty: {oi.Quantity})"));
                csv.AppendLine($"{order.Id},{order.User.FirstName} {order.User.LastName},{order.User.Email},{order.OrderDate:yyyy-MM-dd},{order.Status},{order.TotalAmount:C},{items}");
            }

            var bytes = Encoding.UTF8.GetBytes(csv.ToString());
            return File(bytes, "text/csv", $"orders_export_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
        }

        public async Task<IActionResult> Statistics()
        {
            var stats = new
            {
                TotalOrders = await _context.Orders.CountAsync(),
                PendingOrders = await _context.Orders.CountAsync(o => o.Status == "Pending"),
                ProcessingOrders = await _context.Orders.CountAsync(o => o.Status == "Processing"),
                ShippedOrders = await _context.Orders.CountAsync(o => o.Status == "Shipped"),
                DeliveredOrders = await _context.Orders.CountAsync(o => o.Status == "Delivered"),
                CancelledOrders = await _context.Orders.CountAsync(o => o.Status == "Cancelled"),
                TotalRevenue = await _context.Orders.Where(o => o.Status == "Delivered").SumAsync(o => o.TotalAmount),
                AverageOrderValue = await _context.Orders.Where(o => o.Status == "Delivered").AverageAsync(o => o.TotalAmount),
                OrdersThisMonth = await _context.Orders.CountAsync(o => o.OrderDate.Month == DateTime.Now.Month && o.OrderDate.Year == DateTime.Now.Year),
                RevenueThisMonth = await _context.Orders.Where(o => o.Status == "Delivered" && o.OrderDate.Month == DateTime.Now.Month && o.OrderDate.Year == DateTime.Now.Year).SumAsync(o => o.TotalAmount)
            };

            return View(stats);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                // Soft delete - mark as cancelled
                order.Status = "Cancelled";
                await _context.SaveChangesAsync();
                
                TempData["SuccessMessage"] = $"Order #{id} has been cancelled";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
