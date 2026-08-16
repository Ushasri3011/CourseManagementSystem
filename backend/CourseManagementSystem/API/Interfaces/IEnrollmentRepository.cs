using CourseManagementSystem.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace CourseManagementSystem.API.Interfaces
{
    public interface IEnrollmentRepository
    {
        Task<Enrollment> EnrollStudentAsync(Enrollment enrollment);
        Task<IEnumerable<Enrollment>> GetAllAsync();

        Task<bool> IsAlreadyEnrolledAsync(int studentID, int courseID);
    }
}
