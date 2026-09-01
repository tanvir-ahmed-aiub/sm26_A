using AutoMapper;
using BLL.Models;
using DAL.EF.Tables;

namespace BLL
{
    public class MappingProfile : Profile
    {
        public MappingProfile() {
            CreateMap<Department, DepartmentModel>().ReverseMap();
        }
    }
}
