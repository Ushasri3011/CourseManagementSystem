using CourseManagementSystem.API.Interfaces;
using CourseManagementSystem.API.Models;
using CourseManagementSystem.API.Data;
using CourseManagementSystem.API.DTOs;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CourseManagementSystem.API.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDBContext _dbcontext;
        public StudentRepository(AppDBContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<IEnumerable<Student>> GetAllAsync()
        {
            return await _dbcontext.Students.ToListAsync();
        }

        public async Task<Student> GetByIDAsync(int id)
        {
            return await _dbcontext.Students.FindAsync(id);
        }

        public async Task<Student> AddAsync(Student student)
        {
            await _dbcontext.Students.AddAsync(student);
            await _dbcontext.SaveChangesAsync();
            return student;
        }

        public async Task<Student?> UpdateAsync(int id,Student student)
        {
            var students =await _dbcontext.Students.FindAsync(id);
            if (students == null)
            {
                return null;
            }
            students.Name = student.Name;
            students.Email = student.Email;
            students.Phone = student.Phone;
            await _dbcontext.SaveChangesAsync();
            return students;

        }
        public async Task<bool> DeleteAsync(int id)
        {
            var student =await _dbcontext.Students.FindAsync(id);
            if (student == null)
            {
                return false;
            }
             _dbcontext.Students.Remove(student);
            await _dbcontext.SaveChangesAsync();
            return true;

        }


        public async Task<Student?> GetStudentWithCoursesAsync(int id)
        {
            return await _dbcontext.Students.Include(s => s.Enrollments).ThenInclude(e => e.Course).FirstOrDefaultAsync(s => s.Id == id);
        }
    }
}
