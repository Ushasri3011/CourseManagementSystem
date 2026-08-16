using AutoMapper;
using CourseManagementSystem.API.DTOs;
using CourseManagementSystem.API.Models;
using CourseManagementSystem.API.Interfaces;

namespace CourseManagementSystem.API.Interfaces
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<StudentService> _logger;
        public StudentService(IStudentRepository studentRepository, IMapper mapper, ILogger<StudentService> logger)
        {
            _studentRepository = studentRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<StudentDto>> GetAllAsync()
        {
            _logger.LogInformation("Fetching all Students");
            var student = await _studentRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<StudentDto>>(student);

        }
        public async Task<StudentDto?> GetByIDAsync(int id)
        {
            _logger.LogInformation("Fetching all Student by Id");
            var student = await _studentRepository.GetByIDAsync(id);
            if (student == null)
            {
                _logger.LogWarning("Student Not Found. Id: {id}",id);
                return null;
            }
            return _mapper.Map<StudentDto>(student);

        }

        public async Task<StudentDto> AddAsync(CreateStudentDto studentdto)
        {
            var student = _mapper.Map<Student>(studentdto);
            var result = await _studentRepository.AddAsync(student);
            _logger.LogInformation("Student added successfully");
            return _mapper.Map<StudentDto>(result);

        }
        public async Task<bool> DeleteAsync(int id)
        {
            return await _studentRepository.DeleteAsync(id);

        }
        public async Task<StudentDto?> UpdateAsync(int id, UpdateStudentDto updatedstudent)
        {

            var Updatestudent = _mapper.Map<Student>(updatedstudent);
            var result = await _studentRepository.UpdateAsync(id, Updatestudent);

            if (result == null)
            {
                _logger.LogWarning("Student Not Found");
                return null;
            }
            _logger.LogInformation("Student Deleted Successfully");
            return _mapper.Map<StudentDto>(result);
        }

        public async Task<StudentCoursesDto?> GetStudentWithCoursesAsync(int id)
        {
            var student = await _studentRepository.GetStudentWithCoursesAsync(id);
            if (student == null)
            {
                _logger.LogWarning("Student Not Found");
                return null;
            }
            return new StudentCoursesDto
            {
                ID = student.Id,
                Name = student.Name,

                Courses = student.Enrollments
           .Select(e => new CourseInfo
           {
               Id = e.Course.Id,
               Title = e.Course.Title
           })
           .ToList()
            };
        }
    }
}
