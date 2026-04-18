using ADHDsBestFriend.Data;
using ADHDsBestFriend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ADHDsBestFriend.Pages.Courses
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Course Course { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var course = await _context.Courses.FirstOrDefaultAsync(c => c.Id == id);

            if (course == null)
            {
                return NotFound();
            }

            Course = course;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var existingCourse = await _context.Courses.FirstOrDefaultAsync(c => c.Id == Course.Id);

            if (existingCourse == null)
            {
                return NotFound();
            }

            existingCourse.Name = Course.Name;
            existingCourse.Code = Course.Code;
            existingCourse.Description = Course.Description;

            await _context.SaveChangesAsync();

            return RedirectToPage("/Courses/Index");
        }
    }
}