using OnlineShopDVD.Models;
using OnlineShopDVD.Data;

namespace OnlineShopDVD.Services
{
    public interface ICartService
    {
        List<CartItem> GetCartItems(ISession session);
        void AddToCart(ISession session, int dvdId, int quantity);
        void UpdateCartItem(ISession session, int dvdId, int quantity);
        void RemoveFromCart(ISession session, int dvdId);
        void ClearCart(ISession session);
        decimal GetCartTotal(ISession session);
        Task<decimal> GetCartTotalAsync(ISession session, ApplicationDbContext context);
        int GetCartItemCount(ISession session);
    }
}
