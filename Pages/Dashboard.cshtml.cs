using ADHDsBestFriend.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ADHDsBestFriend.Pages
{
    public class DashboardModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DashboardModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public int TotalCourses { get; set; }
        public int TotalTasks { get; set; }
        public int DueSoonCount { get; set; }
        public int OverdueCount { get; set; }

        public List<TaskDisplayItem> DueSoonTasks { get; set; } = new();
        public List<TaskDisplayItem> OverdueTasks { get; set; } = new();

        public async Task OnGetAsync()
        {
            var today = DateTime.Today;
            var nextWeek = today.AddDays(7);

            TotalCourses = await _context.Courses.CountAsync();
            TotalTasks = await _context.Tasks.CountAsync();

            DueSoonTasks = await _context.Tasks
                .Include(t => t.Course)
                .Where(t => t.DueDate >= today && t.DueDate <= nextWeek && t.Status != "Completed")
                .OrderBy(t => t.DueDate)
                .Select(t => new TaskDisplayItem
                {
                    Title = t.Title,
                    CourseName = t.Course != null ? t.Course.Name : "No Course",
                    DueDate = t.DueDate,
                    Priority = t.Priority
                })
                .ToListAsync();

            OverdueTasks = await _context.Tasks
                .Include(t => t.Course)
                .Where(t => t.DueDate < today && t.Status != "Completed")
                .OrderBy(t => t.DueDate)
                .Select(t => new TaskDisplayItem
                {
                    Title = t.Title,
                    CourseName = t.Course != null ? t.Course.Name : "No Course",
                    DueDate = t.DueDate,
                    Priority = t.Priority
                })
                .ToListAsync();

            DueSoonCount = DueSoonTasks.Count;
            OverdueCount = OverdueTasks.Count;
        }

        public class TaskDisplayItem
        {
            public string Title { get; set; } = string.Empty;
            public string CourseName { get; set; } = string.Empty;
            public DateTime DueDate { get; set; }
            public string Priority { get; set; } = string.Empty;

            public string PriorityClass => Priority.ToLower().Replace(" ", "-");
        }
    }
}