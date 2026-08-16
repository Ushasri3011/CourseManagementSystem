using CourseManagementSystem.API.Interfaces;
using CourseManagementSystem.API.Models;
using CourseManagementSystem.API.Data;
using CourseManagementSystem.API.DTOs;
using Microsoft.EntityFrameworkCore;

namespace CourseManagementSystem.API.Repositories
{
    public class CourseRepository: ICourseRepository
    {
        private readonly AppDBContext _dbContext;
        public CourseRepository(AppDBContext dBContext)
        {
            _dbContext = dBContext;

        }

        public async Task<IEnumerable<Course>> GetAllAsync()
        {
            return await _dbContext.Courses.ToListAsync();
        }

        public async Task<Course?> GetByIDAsync(int id)
        {
            return await _dbContext.Courses.FindAsync(id);
        }

        public async Task<Course> AddAsync(Course course)
        {
            await _dbContext.Courses.AddAsync(course);
            await _dbContext.SaveChangesAsync();
            return course;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var course = await _dbContext.Courses.FindAsync(id);
            if (course == null)
            {
                return false;
            }
             _dbContext.Courses.Remove(course);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<Course?> UpdateAsync(int id, UpdateCourseDto updatedcourse)
        {
            var course = await _dbContext.Courses.FindAsync(id);
            if (course == null)
            {
                return null;
            }
            course.Title = updatedcourse.Title;
            course.Description = updatedcourse.Description;
            course.Duration = updatedcourse.Duration;
            course.Fees = updatedcourse.Fees;

            await _dbContext.SaveChangesAsync();
            return course;
        }
    }
}
