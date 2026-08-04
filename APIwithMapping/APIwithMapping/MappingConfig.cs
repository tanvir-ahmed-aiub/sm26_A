using APIwithMapping.EF.Tables;
using APIwithMapping.Models;
using AutoMapper;

namespace APIwithMapping
{
    public class MappingConfig: Profile
    {
        public MappingConfig() {
            CreateMap<Department, DepartmentModel>().ReverseMap();
            CreateMap<Department, DepartmentStudentModel>().ReverseMap();
            CreateMap<Department, DepartmentCourseModel>().ReverseMap();
            CreateMap<Student,StudentModel>().ReverseMap();
            CreateMap<Student, StudentInfoModel>().ForMember(
                    dest=>dest.DeptName,
                    src=>src.MapFrom(s=>s.Dept.Name)
                );

            CreateMap<Department, DepartmentInfoModel>().ForMember(
                    dest=>dest.CountofStudents,
                    src=>src.MapFrom(s=>s.Students.Count)
                ).ForMember(
                    dest => dest.CountofCourses,
                    src => src.MapFrom(s => s.Couses.Count)
                );
                
            CreateMap<Couse,CourseModel>().ReverseMap();
        }
    }
}
