using System.ComponentModel.DataAnnotations;

namespace OnlineShopDVD.Models
{
	public class Review
	{
		public int Id { get; set; }

		[Required]
		public string UserId { get; set; } = string.Empty;
		public ApplicationUser User { get; set; } = null!;

		[Required]
		public int DVDId { get; set; }
		public DVD DVD { get; set; } = null!;

		[Range(1, 5)]
		public int Rating { get; set; }

		[StringLength(2000)]
		public string? Comment { get; set; }

		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

		public bool IsApproved { get; set; } = false;
	}
}


