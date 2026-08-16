using CourseManagementSystem.API.DTOs;
using CourseManagementSystem.API.Interfaces;
using CourseManagementSystem.API.Mappings;
using CourseManagementSystem.API.Models;
using CourseManagementSystem.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CourseManagementSystem.API.Controllers
{
   [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            return Ok(await _studentService.GetAllAsync());
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIDAsync(int id)
        {
            var student = await _studentService.GetByIDAsync(id);
            if (student == null)
            {
                return NotFound("Student Not Found");
            }
            return Ok(student);
        }

        [HttpPost]
        public async Task<IActionResult> AddAsync(CreateStudentDto student)
        {
            var result = await _studentService.AddAsync(student);
            return Ok(result);
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var deleted = await _studentService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound("Student Not Found");
            }
            return Ok("Student Deleted Successfully");
        }
        [HttpPut]
        public async Task<IActionResult> UpdateAsync(int id, UpdateStudentDto studentdto)
        {


            var student = await _studentService.UpdateAsync(id, studentdto);
            if (student == null)
            {
                return NotFound("Student Not Found");
            }
            return Ok(student);

        }

        [HttpGet("{id}/courses")]
        public async Task<IActionResult> GetStudentWithCoursesAsync(int id)
        {
            var student = await _studentService.GetStudentWithCoursesAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            return Ok(student);
        }
    }

}

