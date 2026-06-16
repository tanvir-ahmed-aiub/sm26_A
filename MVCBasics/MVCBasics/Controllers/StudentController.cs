using Microsoft.AspNetCore.Mvc;
using MVCBasics.Models;


namespace MVCBasics.Controllers
{
    [Route("students")]
    public class StudentController : Controller
    {
        //Annotation
        [Route("info")]
        public IActionResult Index()
        {
            Student[] students = new Student[10];
            for (int i = 1; i <= 10; i++) {
                students[i-1] = new Student() { 
                    Name = "Student "+i,
                    Id = i
                };
            }

            ViewBag.Students = students;    
            return View();
        }
        [Route("details/{id:int}/{name}")]
        public IActionResult Details(int id, string name) {
            ViewBag.Id = id;
            ViewBag.Name = name;
            return View();
        }
        [Route("login")]
        public IActionResult Login() { 
            return View();
        }
    }
}
