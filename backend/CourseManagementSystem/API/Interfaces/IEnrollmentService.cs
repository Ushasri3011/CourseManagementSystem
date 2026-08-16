using CourseManagementSystem.API.DTOs;
using CourseManagementSystem.API.Models;

namespace CourseManagementSystem.API.Interfaces
{
    public interface IEnrollmentService
    {
        Task<EnrollmentDto> EnrollStudentAsync(CreateEnrollmentDto dto);

        Task<IEnumerable<EnrollmentDto>> GetAllAsync();
    }
}
