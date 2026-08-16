using CourseManagementSystem.API.DTOs;
using CourseManagementSystem.API.Models;

namespace CourseManagementSystem.API.Interfaces
{
    public interface IStudentRepository
    {
        Task<IEnumerable<Student>> GetAllAsync();

        Task<Student?> GetByIDAsync(int id);

        Task<Student> AddAsync(Student student);

        Task<Student?> UpdateAsync(int id, Student student);

        Task<bool> DeleteAsync(int id);
        Task<Student?> GetStudentWithCoursesAsync(int id);
    }
}
