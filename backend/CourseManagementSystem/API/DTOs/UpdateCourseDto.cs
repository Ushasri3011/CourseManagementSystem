using System.ComponentModel.DataAnnotations;

namespace CourseManagementSystem.API.DTOs
{
    public class UpdateCourseDto
    {
        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        [Range(1, 1000)]
        public int Duration { get; set; }

        [Range(1, 100000)]
        public decimal Fees { get; set; }
    }
}
