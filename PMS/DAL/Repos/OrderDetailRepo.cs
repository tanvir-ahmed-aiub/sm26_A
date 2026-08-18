using DAL.EF;
using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repos
{
    public class OrderDetailRepo
    {
        PmsSm26AContext db;
        public OrderDetailRepo(PmsSm26AContext db)
        {
            this.db = db;
        }

        public List<OrderDetail> Get()
        {
            return db.OrderDetails.ToList();

        }
        public OrderDetail Get(int id)
        {
            return db.OrderDetails.Find(id);

        }
        public OrderDetail Create(OrderDetail p)
        {
            db.OrderDetails.Add(p);
            db.SaveChanges();
            return p;
        }
        public bool Update(OrderDetail p)
        {
            var ex = Get(p.Id);
            
            return db.SaveChanges() > 0;
        }
        public bool Delete(int id)
        {
            var ex = Get(id);
            db.OrderDetails.Remove(ex);
            return db.SaveChanges() > 0;
        }
    }
}
