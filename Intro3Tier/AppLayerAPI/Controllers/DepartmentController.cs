using BLL.Services;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace AppLayerAPI.Controllers
{
   
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("AllowNull")]
    public class DepartmentController : ControllerBase
    {
        DepartmentService service;
        public DepartmentController(DepartmentService service) { 
            this.service = service;
        }
        [EnableCors("AllowNull")]
        [HttpGet("all")]
        public IActionResult All() {
            //call to BLL
            var data = service.Get();
            return Ok(data);

        }
        [HttpGet("fullinfo")]
        public IActionResult GetFullInfo() { 
            var data = service.GetFullInfo();
            return Ok(data);
        }
    }
}
