using System.ComponentModel.DataAnnotations;

namespace OnlineShopDVD.Models
{
	public class ForumThread
	{
		public int Id { get; set; }

		[Required]
		[StringLength(200)]
		public string Title { get; set; } = string.Empty;

		[Required]
		public string UserId { get; set; } = string.Empty;
		public ApplicationUser User { get; set; } = null!;

		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

		public bool IsLocked { get; set; } = false;

		public ICollection<ForumPost> Posts { get; set; } = new List<ForumPost>();
	}
}


