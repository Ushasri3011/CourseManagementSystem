using System.ComponentModel.DataAnnotations;

namespace CourseManagementSystem.API.DTOs
{
    public class CreateEnrollmentDto
    {
        [Required]
        public int CourseID { get; set; }
        [Required]
        public int StudentID { get; set; }
    }
}
