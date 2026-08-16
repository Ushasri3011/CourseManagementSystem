using CourseManagementSystem.API.DTOs;
using CourseManagementSystem.API.Models;
using AutoMapper;
namespace CourseManagementSystem.API.Mappings
{
    public class CourseProfile:Profile
    {
        public CourseProfile() {
            CreateMap<Course, CourseDto>();
            CreateMap<CreateCourseDto, Course>();
            CreateMap<UpdateCourseDto, Course>();
            
            CreateMap<Student, StudentDto>();
            CreateMap<CreateStudentDto, Student>();
            CreateMap<UpdateStudentDto, Student>();

            CreateMap<Enrollment, EnrollmentDto>();
            CreateMap<EnrollmentDto, EnrollmentDto>();
        }
    }
}
