using System.ComponentModel.DataAnnotations;

namespace OnlineShopDVD.Models
{
	public class ForumPost
	{
		public int Id { get; set; }

		[Required]
		public int ForumThreadId { get; set; }
		public ForumThread ForumThread { get; set; } = null!;

		[Required]
		public string UserId { get; set; } = string.Empty;
		public ApplicationUser User { get; set; } = null!;

		[Required]
		[StringLength(4000)]
		public string Content { get; set; } = string.Empty;

		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
		public DateTime? UpdatedAt { get; set; }
	}
}


