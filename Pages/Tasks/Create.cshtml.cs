using ADHDsBestFriend.Data;
using ADHDsBestFriend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ADHDsBestFriend.Pages.Tasks
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public TaskItem TaskItem { get; set; } = new();

        public List<SelectListItem> CourseOptions { get; set; } = new();

        public async Task OnGetAsync()
        {
            await LoadCoursesAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await LoadCoursesAsync();

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var courseExists = await _context.Courses.AnyAsync(c => c.Id == TaskItem.CourseId);
            if (!courseExists)
            {
                ModelState.AddModelError("TaskItem.CourseId", "Please select a valid course.");
                return Page();
            }

            _context.Tasks.Add(TaskItem);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Tasks/Index");
        }

        private async Task LoadCoursesAsync()
        {
            CourseOptions = await _context.Courses
                .OrderBy(c => c.Name)
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = $"{c.Name} ({c.Code})"
                })
                .ToListAsync();
        }
    }
}