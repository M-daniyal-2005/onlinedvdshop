using System.ComponentModel.DataAnnotations;

namespace OnlineShopDVD.Models
{
	public class Advertisement
	{
		public int Id { get; set; }

		[Required]
		[StringLength(150)]
		public string Title { get; set; } = string.Empty;

		[StringLength(300)]
		public string? ImageUrl { get; set; }

		[StringLength(300)]
		public string? TargetUrl { get; set; }

		[StringLength(50)]
		public string Placement { get; set; } = "Homepage"; // Homepage, Sidebar, Header, Footer

		public DateTime StartDate { get; set; } = DateTime.UtcNow;
		public DateTime? EndDate { get; set; }

		public bool IsActive { get; set; } = true;
	}
}


