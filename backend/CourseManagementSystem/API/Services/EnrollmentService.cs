using CourseManagementSystem.API.Interfaces;
using CourseManagementSystem.API.DTOs;
using CourseManagementSystem.API.Models;
using CourseManagementSystem.API.Repositories;
using AutoMapper;

namespace CourseManagementSystem.API.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IEnrollmentRepository _enrollmentrepository;
        private readonly IStudentRepository _studentRepository;
        private readonly ICourseRepository _courseRepository;
        private IMapper _mapper;

        public EnrollmentService(IEnrollmentRepository Enrollmentrepository, IStudentRepository studentRepository, ICourseRepository courseRepository, IMapper mapper)
        {
            _enrollmentrepository = Enrollmentrepository;
            _studentRepository = studentRepository;
            _courseRepository = courseRepository;
            _mapper = mapper;
        }


        public async Task<EnrollmentDto> EnrollStudentAsync(CreateEnrollmentDto dto)
        {
            var student =await _studentRepository.GetByIDAsync(dto.StudentID);
            if (student == null)
            {
                throw new Exception("Student Not FOund");
            }

            var course =await _courseRepository.GetByIDAsync(dto.CourseID);
            if (course == null)
            {
                throw new Exception("Course Not FOund");
            }

            bool alreadyEnrolled = await _enrollmentrepository.IsAlreadyEnrolledAsync(dto.StudentID, dto.CourseID);
            if (alreadyEnrolled)
            {
                throw new Exception("Student is already enrolled to this Course");
            }

            var enrollment = new Enrollment
            {
                StudentId = dto.StudentID,
                CourseId = dto.CourseID,
                EnrollmentDate = DateTime.Now
            };
            var result = await _enrollmentrepository.EnrollStudentAsync(enrollment);
            return _mapper.Map<EnrollmentDto>(result);

        }


        public async Task<IEnumerable<EnrollmentDto>> GetAllAsync()
        {
            var enrollments = await _enrollmentrepository.GetAllAsync();
            return _mapper.Map<IEnumerable<EnrollmentDto>>(enrollments);
        }
    }

}

