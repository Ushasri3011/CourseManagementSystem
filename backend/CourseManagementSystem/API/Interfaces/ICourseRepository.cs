using CourseManagementSystem.API.DTOs;
using CourseManagementSystem.API.Models;

namespace CourseManagementSystem.API.Interfaces
{
    public interface ICourseRepository
    {
        Task<IEnumerable<Course>> GetAllAsync();
        Task<Course?> GetByIDAsync(int id);

        Task<Course> AddAsync(Course course);
            Task<bool> DeleteAsync(int id);
        Task<Course?> UpdateAsync(int id, UpdateCourseDto updatedcourse);

    }
}
