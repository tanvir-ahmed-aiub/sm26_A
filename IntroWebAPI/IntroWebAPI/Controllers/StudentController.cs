using IntroWebAPI.EF;
using IntroWebAPI.EF.Tables;
using IntroWebAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IntroWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        Sm26AContext db;
        public StudentController(Sm26AContext db) { 
            this.db = db;
        }

        [HttpGet]
        public IActionResult All() { 
            var data = db.Students.ToList();
            return Ok(data);
        }
        [HttpGet("{id}")]
        public IActionResult Get(int id) {
            var data = db.Students.Find(id);
            return Ok(data);
        }
        [HttpGet("scholarships")]
        public IActionResult Get() { 
            var data = (from s in db.Students
                       where s.Cgpa >=3.75
                       select s).ToList();
            return Ok(data);
        }
        [HttpGet("probation")]
        public IActionResult Probation()
        {
            var data = (from s in db.Students
                        where s.Cgpa < 2.50
                        select s).ToList();
            return Ok(data);
        }
        [HttpPost("create")]
        public IActionResult Create(StudentModel s) {
            //validation applied by APIController

            var st = new Student() { 
                Name = s.Name,
                Address = s.Address,
                DeptId = s.DeptId
            };

            db.Students.Add(st);
            db.SaveChanges();
            return Created();
        }
    }
}
