using CourseManagementSystem.API.DTOs;
using CourseManagementSystem.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CourseManagementSystem.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentService _enrollmentservice;
        public EnrollmentsController(IEnrollmentService enrollmentsevice)
        {
            _enrollmentservice = enrollmentsevice;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _enrollmentservice.GetAllAsync();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> EnrollStudent(CreateEnrollmentDto dto)
        {
            var result = await _enrollmentservice.EnrollStudentAsync(dto);
            return Ok(result);
        }

    }
}
