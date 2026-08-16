using CourseManagementSystem.API.DTOs;
using CourseManagementSystem.API.Models;

namespace CourseManagementSystem.API.Interfaces
{
    public interface IStudentService
    {
        Task<IEnumerable<StudentDto>> GetAllAsync();
        Task<StudentDto?> GetByIDAsync(int id);

        Task<StudentDto> AddAsync(CreateStudentDto studentsdto);
        Task<bool> DeleteAsync(int id);
        Task<StudentDto?> UpdateAsync(int id, UpdateStudentDto updatedcourse);

        Task<StudentCoursesDto?> GetStudentWithCoursesAsync(int id);
    }
}
