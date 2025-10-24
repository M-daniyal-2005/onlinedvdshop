using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineShopDVD.Models
{
	public class Promotion
	{
		public int Id { get; set; }

		[Required]
		[StringLength(150)]
		public string Name { get; set; } = string.Empty;

		[StringLength(500)]
		public string? Description { get; set; }

		[Range(0, 100)]
		[Column(TypeName = "decimal(5,2)")]
		public decimal DiscountPercent { get; set; }

		public DateTime StartDate { get; set; }
		public DateTime EndDate { get; set; }

		public bool IsActive { get; set; } = true;

		// Optional: Scope a promotion to a specific DVD
		public int? DVDId { get; set; }
		public DVD? DVD { get; set; }
	}
}


