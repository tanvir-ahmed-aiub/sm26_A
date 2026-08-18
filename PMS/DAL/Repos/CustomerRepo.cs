using DAL.EF;
using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repos
{
    public class CustomerRepo
    {
        PmsSm26AContext db;
        public CustomerRepo(PmsSm26AContext db)
        {
            this.db = db;
        }

        public List<Customer> Get()
        {
            return db.Customers.ToList();

        }
        public Customer Get(int id)
        {
            return db.Customers.Find(id);

        }
        public bool Create(Customer p)
        {
            db.Customers.Add(p);
            return db.SaveChanges() > 0;
        }
        public bool Update(Customer p)
        {
            var ex = Get(p.Id);
            ex.Name = p.Name;
            
            return db.SaveChanges() > 0;
        }
        public bool Delete(int id)
        {
            var ex = Get(id);
            db.Customers.Remove(ex);
            return db.SaveChanges() > 0;
        }
    }
}
