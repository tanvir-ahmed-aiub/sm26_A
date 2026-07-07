using IntroDBFirstEF.EF;
using Microsoft.AspNetCore.Mvc;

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
            return View();
        }
    }
}
