using CourseManagementSystem.API.DTOs;
using CourseManagementSystem.API.Models;

namespace CourseManagementSystem.API.Interfaces
{
    public interface ICourseService
    {
        Task<IEnumerable<CourseDto>> GetAllAsync();
        Task<CourseDto?> GetByIDAsync(int id);

        Task<CourseDto> AddAsync(CreateCourseDto course);
        Task<bool> DeleteAsync(int id);
        Task<CourseDto?> UpdateAsync(int id, UpdateCourseDto updatedcourse);
    }
}
