using System.ComponentModel.DataAnnotations;

namespace OnlineShopDVD.Models
{
	public class Supplier
	{
		public int Id { get; set; }

		[Required]
		[StringLength(150)]
		public string Name { get; set; } = string.Empty;

		[StringLength(150)]
		public string? ContactName { get; set; }

		[StringLength(150)]
		public string? Email { get; set; }

		[StringLength(50)]
		public string? Phone { get; set; }

		[StringLength(250)]
		public string? Address { get; set; }

		public bool IsActive { get; set; } = true;

		public ICollection<PurchaseInvoice> PurchaseInvoices { get; set; } = new List<PurchaseInvoice>();
	}
}


