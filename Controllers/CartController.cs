using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShopDVD.Data;
using OnlineShopDVD.Models;
using OnlineShopDVD.Services;

namespace OnlineShopDVD.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ICartService _cartService;

        public CartController(ApplicationDbContext context, ICartService cartService)
        {
            _context = context;
            _cartService = cartService;
        }

        public async Task<IActionResult> Index()
        {
            var cartItems = _cartService.GetCartItems(HttpContext.Session);
            var dvdIds = cartItems.Select(x => x.DVDId).ToList();
            
            var dvds = await _context.DVDs
                .Where(d => dvdIds.Contains(d.Id))
                .ToListAsync();

            foreach (var cartItem in cartItems)
            {
                var dvd = dvds.FirstOrDefault(d => d.Id == cartItem.DVDId);
                if (dvd != null)
                {
                    cartItem.Title = dvd.Title;
                    cartItem.Price = dvd.Price;
                    cartItem.ImageUrl = dvd.ImageUrl;
                }
            }

            ViewBag.CartTotal = await _cartService.GetCartTotalAsync(HttpContext.Session, _context);
            return View(cartItems);
        }

        [HttpPost]
        public IActionResult UpdateQuantity(int dvdId, int quantity)
        {
            _cartService.UpdateCartItem(HttpContext.Session, dvdId, quantity);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult RemoveItem(int dvdId)
        {
            _cartService.RemoveFromCart(HttpContext.Session, dvdId);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Checkout()
        {
            var cartItems = _cartService.GetCartItems(HttpContext.Session);
            if (!cartItems.Any())
            {
                return RedirectToAction("Index");
            }

            var checkoutViewModel = new CheckoutViewModel
            {
                CartItems = cartItems,
                TotalAmount = await _cartService.GetCartTotalAsync(HttpContext.Session, _context)
            };

            return View(checkoutViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            var cartItems = _cartService.GetCartItems(HttpContext.Session);
            if (!cartItems.Any())
            {
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                var order = new Order
                {
                    UserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value!,
                    OrderDate = DateTime.UtcNow,
                    Status = "Pending",
                    TotalAmount = await _cartService.GetCartTotalAsync(HttpContext.Session, _context),
                    ShippingAddress = model.ShippingAddress,
                    ShippingCity = model.ShippingCity,
                    ShippingPostalCode = model.ShippingPostalCode,
                    Notes = model.Notes
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                var dvdIds = cartItems.Select(x => x.DVDId).ToList();
                var dvds = await _context.DVDs
                    .Where(d => dvdIds.Contains(d.Id))
                    .ToListAsync();

                foreach (var cartItem in cartItems)
                {
                    var dvd = dvds.FirstOrDefault(d => d.Id == cartItem.DVDId);
                    if (dvd != null)
                    {
                        var orderItem = new OrderItem
                        {
                            OrderId = order.Id,
                            DVDId = cartItem.DVDId,
                            Quantity = cartItem.Quantity,
                            UnitPrice = dvd.Price,
                            TotalPrice = dvd.Price * cartItem.Quantity
                        };

                        _context.OrderItems.Add(orderItem);

                        // Update stock
                        dvd.StockQuantity -= cartItem.Quantity;
                    }
                }

                await _context.SaveChangesAsync();
                _cartService.ClearCart(HttpContext.Session);

                return RedirectToAction("OrderConfirmation", new { orderId = order.Id });
            }

            model.CartItems = cartItems;
            model.TotalAmount = await _cartService.GetCartTotalAsync(HttpContext.Session, _context);
            return View(model);
        }

        public IActionResult OrderConfirmation(int orderId)
        {
            ViewBag.OrderId = orderId;
            return View();
        }
    }
}
