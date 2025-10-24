using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineShopDVD.Models
{
	public class PurchaseInvoice
	{
		public int Id { get; set; }

		[Required]
		public int SupplierId { get; set; }
		public Supplier Supplier { get; set; } = null!;

		[Required]
		public int DVDId { get; set; }
		public DVD DVD { get; set; } = null!;

		[Required]
		[Range(1, int.MaxValue)]
		public int Quantity { get; set; }

		[Required]
		[Column(TypeName = "decimal(18,2)")]
		public decimal Cost { get; set; }

		public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;
	}
}


