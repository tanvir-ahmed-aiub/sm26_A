using DAL.EF;
using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repos
{
    public class ProductRepo
    {
        PmsSm26AContext db;
        public ProductRepo(PmsSm26AContext db) { 
            this.db = db;
        }

        public List<Product> Get() {
            return db.Products.ToList();
        
        }
        public Product Get(int id)
        {
            return db.Products.Find(id);

        }
        public bool Create(Product p) { 
            db.Products.Add (p);
            return db.SaveChanges() > 0;
        }
        public bool Update(Product p) {
            var ex = Get(p.Id);
            ex.Qty  = p.Qty;
            ex.Price = p.Price;
            ex.Name = p.Name;
            return db.SaveChanges()>0;
        }
        public bool Delete(int id) { 
            var ex = Get(id);   
            db.Products.Remove(ex);
            return db.SaveChanges() > 0;
        }
    }
}
