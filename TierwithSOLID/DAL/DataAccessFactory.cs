using DAL.EF;
using DAL.EF.Tables;
using DAL.Interfaces;
using DAL.Repos;

namespace DAL
{
    public class DataAccessFactory
    {
        Sm26AContext db;
        public DataAccessFactory(Sm26AContext db) { 
            this.db = db;
        }
        public IRepo<Department, int> DepartmentData() {
            return new DepartmentRepo(db);
        }
        public IDepartmentFeature DepartmentFeature() {
            return new DepartmentRepo(db);
        }
        public IRepo<Couse, int> CourseData() {
            return new CourseRepo(db);
        }
    }
}
