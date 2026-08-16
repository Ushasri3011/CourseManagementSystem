namespace CourseManagementSystem.API.DTOs
{
    public class StudentCoursesDto
    {
        public int ID {  get; set; }
        public string Name { get; set; } = string.Empty;
        public List<CourseInfo> Courses { get; set; } = new();
    }
}
