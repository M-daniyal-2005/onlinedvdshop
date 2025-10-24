using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShopDVD.Data;
using OnlineShopDVD.Models;

namespace OnlineShopDVD.Controllers
{
	public class ForumController : Controller
	{
		private readonly ApplicationDbContext _context;
		private readonly UserManager<ApplicationUser> _userManager;

		public ForumController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
		{
			_context = context;
			_userManager = userManager;
		}

		public async Task<IActionResult> Index()
		{
			var threads = await _context.ForumThreads
				.Include(t => t.User)
				.Include(t => t.Posts)
				.OrderByDescending(t => t.CreatedAt)
				.ToListAsync();
			return View(threads);
		}

		public async Task<IActionResult> Details(int id)
		{
			var thread = await _context.ForumThreads
				.Include(t => t.User)
				.Include(t => t.Posts).ThenInclude(p => p.User)
				.FirstOrDefaultAsync(t => t.Id == id);
			if (thread == null) return NotFound();
			return View(thread);
		}

		[Authorize]
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> CreateThread(string title, string content)
		{
			if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(content))
			{
				TempData["Error"] = "Title and content are required.";
				return RedirectToAction(nameof(Index));
			}
			var userId = _userManager.GetUserId(User)!;
			var thread = new ForumThread { Title = title, UserId = userId };
			_context.ForumThreads.Add(thread);
			await _context.SaveChangesAsync();
			var post = new ForumPost { ForumThreadId = thread.Id, UserId = userId, Content = content };
			_context.ForumPosts.Add(post);
			await _context.SaveChangesAsync();
			return RedirectToAction(nameof(Details), new { id = thread.Id });
		}

		[Authorize]
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Reply(int threadId, string content)
		{
			var thread = await _context.ForumThreads.FindAsync(threadId);
			if (thread == null || thread.IsLocked) return BadRequest();
			var userId = _userManager.GetUserId(User)!;
			var post = new ForumPost { ForumThreadId = threadId, UserId = userId, Content = content };
			_context.ForumPosts.Add(post);
			await _context.SaveChangesAsync();
			return RedirectToAction(nameof(Details), new { id = threadId });
		}

		[Authorize(Policy = "RequireModerator")]
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Lock(int id)
		{
			var thread = await _context.ForumThreads.FindAsync(id);
			if (thread == null) return NotFound();
			thread.IsLocked = true;
			await _context.SaveChangesAsync();
			return RedirectToAction(nameof(Details), new { id });
		}
	}
}


