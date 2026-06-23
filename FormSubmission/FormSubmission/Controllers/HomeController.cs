using FormSubmission.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace FormSubmission.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public IActionResult Login() { 
            return View();
        }
        [HttpPost]
        public IActionResult Login(string Username, string Password) { 
            return View();
        }
        [HttpGet]
        public IActionResult Registration() {
            return View(new Registration());
        }
        [HttpPost]
        public IActionResult Registration(Registration obj) {

            if (ModelState.IsValid) { //validation
                return RedirectToAction("Login", "Home"); //Actionname, Controller name
            }

            return View(obj);
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
