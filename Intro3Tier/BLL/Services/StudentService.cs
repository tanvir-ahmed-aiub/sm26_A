using AutoMapper;
using BLL.Models;
using DAL.EF.Tables;
using DAL.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public class StudentService
    {
        StudentRepo repo;
        IMapper mapper;
        public StudentService(StudentRepo repo,IMapper mapper)
        {
            this.repo = repo;
            this.mapper = mapper;
        }
        public List<StudentModel> Get() {
            var data = repo.Get();
            return mapper.Map<List<StudentModel>>(data);
        }
        public StudentModel Get(int id) { 
            var data = repo.Get(id);
            return mapper.Map<StudentModel>(data);
        }
        public bool Create(StudentModel student) {
            var mapped = mapper.Map<Student>(student);
            return repo.Create(mapped);
        }
        public bool Update(StudentModel student) {
            var mapped = mapper.Map<Student>(student);
            return repo.Update(mapped);
        }
        public bool Delete(int id) { 
            return repo.Delete(id);
        }
        public StudentDeptModel GetwithDept(int id) {
            var data = repo.GetwithDept(id);
            return mapper.Map<StudentDeptModel>(data);
        }
    }
}
