using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShopDVD.Data;
using OnlineShopDVD.Models;

namespace OnlineShopDVD.Controllers
{
	public class MediaController : Controller
	{
		private readonly ApplicationDbContext _context;

		public MediaController(ApplicationDbContext context)
		{
			_context = context;
		}

		[AllowAnonymous]
		public async Task<IActionResult> Preview(int dvdId)
		{
			var asset = await _context.MediaAssets.Where(m => m.DVDId == dvdId && m.IsPreview)
				.OrderByDescending(m => m.CreatedAt)
				.FirstOrDefaultAsync();
			if (asset == null) return NotFound();
			var contentType = asset.MediaType == "video" ? "video/mp4" : "audio/mpeg";
			return PhysicalFile(asset.FilePath, contentType, enableRangeProcessing: true);
		}

		[Authorize]
		public async Task<IActionResult> Download(int id)
		{
			var asset = await _context.MediaAssets.FindAsync(id);
			if (asset == null) return NotFound();
			var contentType = asset.MediaType == "video" ? "video/mp4" : "audio/mpeg";
			var fileName = System.IO.Path.GetFileName(asset.FilePath);
			return PhysicalFile(asset.FilePath, contentType, fileName);
		}

		[Authorize(Policy = "ManageContent")]
		public IActionResult Upload(int dvdId)
		{
			ViewBag.DVDId = dvdId;
			return View();
		}

		[Authorize(Policy = "ManageContent")]
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Upload(int dvdId, string mediaType, bool isPreview, IFormFile file)
		{
			if (file == null || file.Length == 0) {
				ModelState.AddModelError("file", "File required");
				ViewBag.DVDId = dvdId;
				return View();
			}
			var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "media");
			Directory.CreateDirectory(uploadsDir);
			var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
			var filePath = Path.Combine(uploadsDir, fileName);
			using (var stream = new FileStream(filePath, FileMode.Create))
			{
				await file.CopyToAsync(stream);
			}
			var asset = new MediaAsset { DVDId = dvdId, MediaType = mediaType, IsPreview = isPreview, FilePath = Path.Combine("wwwroot", "uploads", "media", fileName) };
			// Use PhysicalFile requires absolute path; we saved absolute path
			asset.FilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "media", fileName);
			_context.MediaAssets.Add(asset);
			await _context.SaveChangesAsync();
			return RedirectToAction("Details", "DVD", new { id = dvdId });
		}
	}
}


