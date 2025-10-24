using System.ComponentModel.DataAnnotations;

namespace OnlineShopDVD.Models
{
	public class MediaAsset
	{
		public int Id { get; set; }

		[Required]
		public int DVDId { get; set; }
		public DVD DVD { get; set; } = null!;

		[Required]
		[StringLength(50)]
		public string MediaType { get; set; } = "audio"; // audio or video

		[Required]
		[StringLength(300)]
		public string FilePath { get; set; } = string.Empty;

		public bool IsPreview { get; set; } = true; // preview vs full download

		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	}
}


