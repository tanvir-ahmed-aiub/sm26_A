using Azure.Core;
using DAL.EF.Tables;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repos
{
    internal class DepartmentRepoV2 : IRepo<Department,int>
    {
        public bool Create(Department obj)
        {
            throw new NotImplementedException();
        }

        public bool Delete(int id)
        {
            throw new NotImplementedException();
        }

        public List<Department> Get()
        {
            throw new NotImplementedException();
        }

        public Department Get(int id)
        {
            throw new NotImplementedException();
        }

        public List<Department> GetAllDept() {
            return new List<Department>();
        }

        public bool Update(Department obj)
        {
            throw new NotImplementedException();
        }
    }
}
