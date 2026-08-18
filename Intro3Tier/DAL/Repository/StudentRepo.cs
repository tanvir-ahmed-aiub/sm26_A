using DAL.EF;
using DAL.EF.Tables;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repository
{
    public class StudentRepo
    {
        Sm26AContext db;
        public StudentRepo(Sm26AContext db) { 
            this.db = db;
        }
        public List<Student> Get() { 
            return db.Students.ToList();
        }
        public Student Get(int id) {
            return db.Students.Find(id);
        }
        public bool Create(Student s) {
            this.db.Students.Add(s);
            return db.SaveChanges()>0;
        }
        public bool Update(Student s) { 
            var exobj = Get(s.Id);
            exobj.Address = s.Address;
            exobj.DeptId = s.DeptId;
            exobj.Name = s.Name;
            return db.SaveChanges()>0;
        }
        public bool Delete(int id) { 
            var exobj = Get(id);    
            db.Students.Remove(exobj);
            return db.SaveChanges()>0;
        }
        public Student GetwithDept(int id) { 
            var data = (from s in db.Students.Include(s=>s.Dept)
                       where s.Id == id
                       select s).FirstOrDefault();
            return data;
        }

    }
}
