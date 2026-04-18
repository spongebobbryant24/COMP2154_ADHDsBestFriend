using System.ComponentModel.DataAnnotations;

namespace ADHDsBestFriend.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        [Display(Name = "Task Title")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [Required]
        [Display(Name = "Due Date")]
        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; } = DateTime.Today;

        [Required]
        [StringLength(20)]
        public string Priority { get; set; } = "Medium";

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Not Started";

        [Display(Name = "Course")]
        public int CourseId { get; set; }

        public Course? Course { get; set; }
    }
}