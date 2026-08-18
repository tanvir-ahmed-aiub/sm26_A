using BLL.Models;
using BLL.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AppLayerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        StudentService service;
        public StudentController(StudentService service) { 
            this.service = service;
        }

        [HttpGet("all")]
        public IActionResult All() {
            var data = service.Get();
            return Ok(data);    
        }
        [HttpGet("{id}")]
        public IActionResult Get(int id) { 
            var data = service.Get(id); 
            return Ok(data);
        }
        [HttpPost("create")]
        public IActionResult Create(StudentModel s) { 
            var rs = service.Create(s);
            if (rs == true) {
                return Created();
            }
            return BadRequest(rs);
        }
        [HttpPost("update")]
        public IActionResult Update(StudentModel s)
        {
            var rs = service.Update(s);
            if (rs == true)
            {
                return Ok();
            }
            return BadRequest(rs);
        }
        [HttpDelete("delete/{id}")]
        public IActionResult Delete(int id)
        {
            var rs = service.Delete(id);
            if (rs == true)
            {
                return Ok();
            }
            return BadRequest(rs);
        }
        [HttpGet("{id}/dept")]
        public IActionResult GetwithDept(int id) { 
            var data =service.GetwithDept(id);
            return Ok(data);
        }
    }
}
