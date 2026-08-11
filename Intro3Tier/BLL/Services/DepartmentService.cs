using AutoMapper;
using BLL.Models;
using DAL.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public class DepartmentService
    {
        DepartmentRepo repo;
        IMapper mapper;
        public DepartmentService(DepartmentRepo repo,IMapper mapper)
        {
            this.repo = repo;
            this.mapper = mapper;
        }
        public List<DepartmentModel> Get() { 
            var data = repo.Get();

            //mapping
            var mapped = mapper.Map<List<DepartmentModel>>(data);
            return mapped;
        }
        public List<DepartmentFullInfo> GetFullInfo() {
            var data = repo.GetWithStudentsandCourses();
            var mapped = mapper.Map<List<DepartmentFullInfo>>(data);
            return mapped;
        }

        
    }
}
