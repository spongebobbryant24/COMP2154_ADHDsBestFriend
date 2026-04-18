using ADHDsBestFriend.Data;
using ADHDsBestFriend.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ADHDsBestFriend.Pages.Tasks
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<TaskItem> Tasks { get; set; } = new();

        public async Task OnGetAsync()
        {
            Tasks = await _context.Tasks
                .Include(t => t.Course)
                .OrderBy(t => t.DueDate)
                .ToListAsync();
        }
    }
}