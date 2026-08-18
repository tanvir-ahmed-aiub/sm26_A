using AutoMapper;
using BLL.Models;
using DAL.EF.Tables;

namespace BLL
{
    public class MappingProfile :Profile
    {
        public MappingProfile() {
            CreateMap<Department,DepartmentModel>().ReverseMap();
            CreateMap<Department, DepartmentFullInfo>()
                .ForMember(
                dest => dest.CountCourses,
                src => src.MapFrom(src => src.Couses.Count))
                .ForMember(
                dest => dest.CountStudents,
                src => src.MapFrom(src => src.Students.Count)
                );
            CreateMap<Student, StudentModel>().ReverseMap();
            CreateMap<Student, StudentDeptModel>()
                .ForMember(d => d.DeptName,
                s => s.MapFrom(s => s.Dept.Name));
               

        }
    }
}
