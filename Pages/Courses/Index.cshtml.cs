using ADHDsBestFriend.Data;
using ADHDsBestFriend.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ADHDsBestFriend.Pages.Courses
{
	public class IndexModel : PageModel
	{
		private readonly ApplicationDbContext _context;

		public IndexModel(ApplicationDbContext context)
		{
			_context = context;
		}

		public List<Course> Courses { get; set; } = new();

		public async Task OnGetAsync()
		{
			Courses = await _context.Courses
				.Include(c => c.Tasks)
				.OrderBy(c => c.Name)
				.ToListAsync();
		}
	}
}