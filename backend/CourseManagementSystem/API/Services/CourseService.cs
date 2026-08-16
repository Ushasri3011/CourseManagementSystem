using AutoMapper;
using CourseManagementSystem.API.DTOs;
using CourseManagementSystem.API.Interfaces;
using CourseManagementSystem.API.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseManagementSystem.API.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _repository;
        private readonly IMapper _mapper;
        public CourseService(ICourseRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        

        public async Task<IEnumerable<CourseDto>> GetAllAsync()
        {
            var courses = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<CourseDto>>(courses);
            //return courses.Select(c => new CourseDto
            //{
            //    Id = c.Id,
            //    Title = c.Title,
            //    Description = c.Description,
            //    Duration = c.Duration,
            //    Fees = c.Fees
            //});

            
        }

        public async Task<CourseDto?> GetByIDAsync(int id)
        {
            var course = await _repository.GetByIDAsync(id);
            if (course == null)
            {
                return null;
            }
            return _mapper.Map<CourseDto>(course);
            //return new CourseDto
            //{
            //    Id = course.Id,
            //    Title= course.Title,
            //    Description = course.Description,
            //    Duration = course.Duration,
            //    Fees = course.Fees
            //};
           
        }

        public async Task<CourseDto> AddAsync(CreateCourseDto dto)
        {
            if (dto.Fees < 1000)
            {
                throw new Exception("Course fee cannot be less than 1000");
            }
            //var course = new Course
            //{
            //    Title = dto.Title,
            //    Description = dto.Description,
            //    Duration = dto.Duration,
            //    Fees = dto.Fees

            //};
            var course = _mapper.Map<Course>(dto);
            var result = await _repository.AddAsync(course);

            //return new CourseDto
            //{
            //    Id = result.Id,
            //    Title = result.Title,
            //    Description = result.Description,
            //    Duration = result.Duration,
            //    Fees = result.Fees
            //};
            return _mapper.Map<CourseDto>(result);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            //var course = await _dbContext.Courses.FindAsync(id);
            //if (course == null)
            //{
            //    return false;
            //}
            //_dbContext.Courses.Remove(course);
            //await _dbContext.SaveChangesAsync();
            return await _repository.DeleteAsync(id);

        }

        public async Task<CourseDto?> UpdateAsync(int id, UpdateCourseDto dto)
        {
            //var updatecourse = new Course
            //{
            //    Title = dto.Title,
            //    Description = dto.Description,
            //    Duration = dto.Duration,
            //    Fees = dto.Fees

            //};
            var updatedcourse = _mapper.Map<Course>(dto);
            var result = await _repository.UpdateAsync(id, dto);

            if (result == null)
            {
                return null;
            }
            return _mapper.Map<CourseDto>(result);
            //return new CourseDto
            //{
            //    Id = result.Id,
            //    Title = result.Title,
            //    Description = result.Description,
            //    Duration = result.Duration,
            //    Fees = result.Fees
            //};
        }
    }
}
