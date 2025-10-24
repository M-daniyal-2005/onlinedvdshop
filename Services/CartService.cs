using System.Text.Json;
using OnlineShopDVD.Models;
using Microsoft.EntityFrameworkCore;
using OnlineShopDVD.Data;

namespace OnlineShopDVD.Services
{
    public class CartService : ICartService
    {
        private const string CartSessionKey = "Cart";

        public List<CartItem> GetCartItems(ISession session)
        {
            var cartJson = session.GetString(CartSessionKey);
            if (string.IsNullOrEmpty(cartJson))
                return new List<CartItem>();

            return JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new List<CartItem>();
        }

        public void AddToCart(ISession session, int dvdId, int quantity)
        {
            var cartItems = GetCartItems(session);
            var existingItem = cartItems.FirstOrDefault(x => x.DVDId == dvdId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cartItems.Add(new CartItem { DVDId = dvdId, Quantity = quantity });
            }

            SaveCartItems(session, cartItems);
        }

        public void UpdateCartItem(ISession session, int dvdId, int quantity)
        {
            var cartItems = GetCartItems(session);
            var item = cartItems.FirstOrDefault(x => x.DVDId == dvdId);

            if (item != null)
            {
                if (quantity <= 0)
                {
                    cartItems.Remove(item);
                }
                else
                {
                    item.Quantity = quantity;
                }
            }

            SaveCartItems(session, cartItems);
        }

        public void RemoveFromCart(ISession session, int dvdId)
        {
            var cartItems = GetCartItems(session);
            cartItems.RemoveAll(x => x.DVDId == dvdId);
            SaveCartItems(session, cartItems);
        }

        public void ClearCart(ISession session)
        {
            session.Remove(CartSessionKey);
        }

        public decimal GetCartTotal(ISession session)
        {
            var cartItems = GetCartItems(session);
            return cartItems.Sum(x => x.Price * x.Quantity);
        }

        public async Task<decimal> GetCartTotalAsync(ISession session, ApplicationDbContext context)
        {
            var cartItems = GetCartItems(session);
            if (!cartItems.Any()) return 0;

            var dvdIds = cartItems.Select(x => x.DVDId).ToList();
            var dvds = await context.DVDs
                .Where(d => dvdIds.Contains(d.Id))
                .ToListAsync();

            decimal total = 0;
            foreach (var cartItem in cartItems)
            {
                var dvd = dvds.FirstOrDefault(d => d.Id == cartItem.DVDId);
                if (dvd != null)
                {
                    total += dvd.Price * cartItem.Quantity;
                }
            }

            return total;
        }

        public int GetCartItemCount(ISession session)
        {
            return GetCartItems(session).Sum(x => x.Quantity);
        }

        private void SaveCartItems(ISession session, List<CartItem> cartItems)
        {
            var cartJson = JsonSerializer.Serialize(cartItems);
            session.SetString(CartSessionKey, cartJson);
        }
    }
}
