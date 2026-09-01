using AutoMapper;
using BLL.Models;
using DAL;
using DAL.Repos;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public class DepartmentService
    {
        DataAccessFactory dataAccess;
        IMapper mapper;
        public DepartmentService(DataAccessFactory repo, IMapper mapper) { 
            this.dataAccess   = repo;
            this.mapper = mapper;
        }
        public List<DepartmentModel> Get() {
            var data = dataAccess.DepartmentData().Get();
            return mapper.Map<List<DepartmentModel>>(data);
        }
        public DepartmentModel GetWithStudents(int id) {
            var data = dataAccess.DepartmentFeature().GetWithStudents(id);
            return mapper.Map<DepartmentModel>(data);
        }
    }
}
