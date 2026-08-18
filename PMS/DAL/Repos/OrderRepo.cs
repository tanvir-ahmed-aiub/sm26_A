using DAL.EF;
using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repos
{
    public class OrderRepo
    {
        PmsSm26AContext db;
        public OrderRepo(PmsSm26AContext db)
        {
            this.db = db;
        }

        public List<Order> Get()
        {
            return db.Orders.ToList();

        }
        public Order Get(int id)
        {
            return db.Orders.Find(id);

        }
        public Order Create(Order p)
        {
            db.Orders.Add(p);
            db.SaveChanges();
            return p;
        }
        public bool Update(Order p)
        {
            var ex = Get(p.Id);
            ex.Amount = p.Amount;
            ex.Date = p.Date;
            ex.Status=p.Status;
            return db.SaveChanges() > 0;
        }
        public bool Delete(int id)
        {
            var ex = Get(id);
            db.Orders.Remove(ex);
            return db.SaveChanges() > 0;
        }
    }
}
