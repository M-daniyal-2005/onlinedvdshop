using System.ComponentModel.DataAnnotations;

namespace OnlineShopDVD.Models
{
	public class CollectionItem
	{
		public int Id { get; set; }

		[Required]
		public string UserId { get; set; } = string.Empty;
		public ApplicationUser User { get; set; } = null!;

		[Required]
		public int DVDId { get; set; }
		public DVD DVD { get; set; } = null!;

		public DateTime AddedAt { get; set; } = DateTime.UtcNow;
	}
}


