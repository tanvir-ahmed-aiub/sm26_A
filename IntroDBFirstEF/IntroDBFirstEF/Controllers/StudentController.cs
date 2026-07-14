using IntroDBFirstEF.EF;
using IntroDBFirstEF.EF.Tables;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IntroDBFirstEF.Controllers
{
    public class StudentController : Controller
    {
        Sm26AContext db;
        public StudentController(Sm26AContext db) { 
            this.db = db;
        }
        public IActionResult Index()
        {
            var data = db.Students.Include(s=>s.Dept).ToList();
            return View(data);
        }
        [HttpGet]
        public IActionResult Edit(int id) {
            var data = db.Students.Find(id);
            var depts = db.Departments.ToList();
            ViewBag.Depts = depts;
            return View(data);
        }

        public IActionResult Scholarship() { 
            var data = (from s in db.Students.Include(s=>s.Dept)
                       where s.Cgpa >=3.75 && s.Id >=1 && s.Id <=3
                       select s).ToList();
            return View(data);
        }

        [HttpPost]
        public IActionResult Edit(Student formObj) {
            var exObj = db.Students.Find(formObj.Id);
            exObj.Name = formObj.Name;
            exObj.Address = formObj.Address;
            exObj.DeptId = formObj.DeptId;
            //no of rows afftcted
            var res = db.SaveChanges();
            if (res > 0) return RedirectToAction("Index");

            var depts = db.Departments.ToList();
            ViewBag.Depts = depts;
            return View(formObj);
        }
        [HttpGet ]
        public IActionResult Delete(int id) {
            var data = db.Students.Find(id);
            return View(data);
        }
        [HttpPost]
        public IActionResult Delete(string Dcsn, int Id) {
            if (Dcsn == "Yes") {
                var data = db.Students.Find(Id);
                db.Students.Remove(data);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
