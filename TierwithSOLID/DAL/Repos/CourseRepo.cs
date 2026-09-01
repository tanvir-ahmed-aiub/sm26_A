using DAL.EF;
using DAL.EF.Tables;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repos
{
    internal class CourseRepo : IRepo<Couse, int>
    {
        Sm26AContext db;
        public CourseRepo(Sm26AContext db)
        {
            this.db = db;
        }
        public bool Create(Couse obj)
        {
            throw new NotImplementedException();
        }

        public bool Delete(int id)
        {
            throw new NotImplementedException();
        }

        public List<Couse> Get()
        {
            throw new NotImplementedException();
        }

        public Couse Get(int id)
        {
            throw new NotImplementedException();
        }

        public bool Update(Couse obj)
        {
            throw new NotImplementedException();
        }
    }
}
