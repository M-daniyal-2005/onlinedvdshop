using Microsoft.AspNetCore.Mvc;
using OnlineShopDVD.Services;

namespace OnlineShopDVD.Controllers
{
    public class NewsController : Controller
    {
        private readonly ICartService _cartService;

        public NewsController(ICartService cartService)
        {
            _cartService = cartService;
        }

        public IActionResult Index()
        {
            ViewBag.CartItemCount = _cartService.GetCartItemCount(HttpContext.Session);
            return View();
        }

        public IActionResult Details(int id)
        {
            ViewBag.CartItemCount = _cartService.GetCartItemCount(HttpContext.Session);
            return View();
        }
    }
}
