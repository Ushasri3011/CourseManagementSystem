using CourseManagementSystem.API.Models;
using CourseManagementSystem.API.Data;
using CourseManagementSystem.API.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CourseManagementSystem.API.Repositories
{
    public class EnrollmentRepository :IEnrollmentRepository
    {
        private readonly AppDBContext _dbcontext;
        public EnrollmentRepository(AppDBContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        public async Task<Enrollment> EnrollStudentAsync(Enrollment enrollment)
        {
            await _dbcontext.AddAsync(enrollment);
            await _dbcontext.SaveChangesAsync();
            return enrollment;
        }

        public async Task<IEnumerable<Enrollment>> GetAllAsync()
        {
            return  _dbcontext.Enrollments.ToList();

        }
        public async Task<bool> IsAlreadyEnrolledAsync(int studentid, int courseid)
        {
            return await _dbcontext.Enrollments.AnyAsync(x => x.StudentId == studentid && x.CourseId == courseid);
        }
    }
}
