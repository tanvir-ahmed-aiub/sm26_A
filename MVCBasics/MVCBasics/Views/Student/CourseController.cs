using Microsoft.AspNetCore.Mvc;
using MVCBasics.Models;

namespace MVCBasics.Views.Student
{
    public class CourseController : Controller
    {
        public IActionResult Index()
        {
            Course[] courses = new Course[10];
            for (int i = 1; i <= 10; i++)
            {
                courses[i - 1] = new Course()
                {
                    Name = "Course " + i,
                    Id = i
                };
            }
            return View(courses); //model binding
        }
        public IActionResult Details(int id)
        {
            var course = new Course() { 
                Id = id,
                Name = "Course "+id
            };
            return View(course); //model binding
        }
}}
