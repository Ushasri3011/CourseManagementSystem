using CourseManagementSystem.API.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CourseManagementSystem.API.Models;
using CourseManagementSystem.API.DTOs;
using Microsoft.EntityFrameworkCore;
using CourseManagementSystem.API.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace CourseManagementSystem.API.Controllers
{
    
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _service;
        public CoursesController(ICourseService service)
        {
            _service = service;

        }

        [HttpGet]
        public async Task<IActionResult> GetCourses()
        {
            return Ok(await _service.GetAllAsync());

           
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCoursesByID(int id)
        {
           var course = await _service.GetByIDAsync(id);
            if (course == null)
            {
                return NotFound("Course Not found");
            }
            return Ok(course);
        }

        [HttpPost]
        public async Task<IActionResult> AddCourse(CreateCourseDto dto)
        {
            
                var result = await _service.AddAsync(dto);

                return Ok(result);
            
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCoursesByID(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound("Course Not Found");
            }
            return Ok("Course Deleted Successfully");


            //_repository.Courses.Remove(course);
            //await _repository.SaveChangesAsync();
            //return Ok("Course Deleted Successfully");
        }


        [HttpPut("{ID}")]
        public async Task<IActionResult> UpdateCourse(int ID, UpdateCourseDto dto)
        {
            var result = await _service.UpdateAsync(ID, dto);

            if (result == null)
            {
                return NotFound("Course NotFound");
            }
            return Ok(result);

        }
    }
}
