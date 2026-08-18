using BLL.Models;
using BLL.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AppLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {

        ProductService service;
        public ProductController(ProductService service) { 
            this.service = service;
        }

        [HttpGet("all")]
        public IActionResult All() {
            var data = service.Get();
            return Ok(data);
        }
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var data = service.Get(id);
            return Ok(data);
        }
        [HttpPost("create")]
        public IActionResult Create(ProductModel m) { 
            var data = service.Create(m);   
            return Ok(data);
        }
        [HttpPut("update")]
        public IActionResult Update(ProductModel m)
        {
            var data = service.Update(m);
            return Ok(data);
        }
        [HttpDelete("delete/{id}")]
        public IActionResult Delete(int id)
        {
            var data = service.Delete(id);
            return Ok(data);
        }

    }
}
