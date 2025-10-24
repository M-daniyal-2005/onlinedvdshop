using System.ComponentModel.DataAnnotations;

namespace OnlineShopDVD.Models
{
    public class CheckoutViewModel
    {
        [Required]
        [StringLength(200)]
        [Display(Name = "Shipping Address")]
        public string ShippingAddress { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        [Display(Name = "City")]
        public string ShippingCity { get; set; } = string.Empty;
        
        [Required]
        [StringLength(20)]
        [Display(Name = "Postal Code")]
        public string ShippingPostalCode { get; set; } = string.Empty;
        
        [StringLength(200)]
        [Display(Name = "Notes (Optional)")]
        public string? Notes { get; set; }
        
        public decimal TotalAmount { get; set; }
        public List<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}
