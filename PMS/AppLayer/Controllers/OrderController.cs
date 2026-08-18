using BLL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AppLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        [HttpPost("place")]
        public IActionResult Place(OrderPlaceModel orderPlaceModel) {
            return Ok();
        }
    }
}
