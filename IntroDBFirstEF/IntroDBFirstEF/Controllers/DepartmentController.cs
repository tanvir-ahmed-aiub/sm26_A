using IntroDBFirstEF.EF;
using IntroDBFirstEF.EF.Tables;
using Microsoft.AspNetCore.Mvc;

namespace IntroDBFirstEF.Controllers
{
    public class DepartmentController : Controller
    {
        //Resolving the dependency
        Sm26AContext db;
        public DepartmentController(Sm26AContext db) {
            this.db = db;
        }

        public IActionResult Index() {
            var data = db.Departments.ToList();
            return View(data);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Department d) { 
            if(ModelState.IsValid) {
                db.Departments.Add(d); //insert 
                db.SaveChanges(); //executes query
                return RedirectToAction("Index");
                
            }
            return View(d);
        }
        public IActionResult Details(int id) {
            //primary key searching
            var data = db.Departments.Find(id);
            return View(data);


        }
    }
}
