using System.ComponentModel.DataAnnotations;

namespace ADHDsBestFriend.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Course Name")]
        public string Name { get; set; } = string.Empty;

        [StringLength(20)]
        [Display(Name = "Course Code")]
        public string? Code { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        public List<TaskItem> Tasks { get; set; } = new();
    }
}