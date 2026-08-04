using APIwithMapping.EF;
using APIwithMapping.EF.Tables;
using APIwithMapping.Models;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APIwithMapping.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        Sm26AContext db;
        IMapper mapper;
        public DepartmentController(Sm26AContext db, IMapper mapper)
        {
            this.db = db;
            this.mapper = mapper;
        }
        [HttpPost("create")]
        public IActionResult Create(DepartmentModel d) {
            var data = mapper.Map<Department>(d);
            db.Departments.Add(data);
            db.SaveChanges();
            return Created();
        }
        [HttpGet("all")]
        public IActionResult ALL() {
            var data = db.Departments.ToList();
            var mapped = mapper.Map<List<DepartmentModel>>(data);
            return Ok(mapped);
        }
        [HttpGet("{id}")]
        public IActionResult Get(int id) {
            var data = db.Departments.Find(id);
            var mapped = mapper.Map<DepartmentModel>(data);
            return Ok(mapped);
        }
        [HttpGet("{id}/students")]
        public IActionResult GetwithStudent(int id) { 
            var data = (from d in db.Departments.Include(dp=>dp.Students)
                       where d.Id == id
                       select d).SingleOrDefault();
            var mapped = mapper.Map<DepartmentStudentModel>(data);
            return Ok(mapped);
            
        }
        [HttpGet("{id}/courses")]
        public IActionResult GetwithCourse(int id)
        {
            var data = (from d in db.Departments.Include(dp => dp.Couses)
                        where d.Id == id
                        select d).SingleOrDefault();
            var mapped = mapper.Map<DepartmentCourseModel>(data);
            return Ok(mapped);

        }

        [HttpGet("{id}/counts")]
        public IActionResult GetCount(int id) {
            var dept = (from d in db.Departments.
                Include(dp => dp.Couses).
                Include(dp => dp.Students)
                where d.Id == id select d).SingleOrDefault();
            var mapped = mapper.Map<DepartmentInfoModel>(dept);
            return Ok(mapped);


        }
    }
}
