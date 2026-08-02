using AutoMapper;
using IntroWebAPI.EF;
using IntroWebAPI.EF.Tables;
using IntroWebAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace IntroWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        Sm26AContext db;
        public CourseController(Sm26AContext db)
        {
            this.db = db;
        }
        [HttpPost("create")]
        public IActionResult Create(CourseModel c) {
            var config = new MapperConfiguration(cfg => {
                cfg.CreateMap<Couse,CourseModel>().ReverseMap();
            });
            var mapper = new Mapper(config);

            var data = mapper.Map<Couse>(c);

            db.Couses.Add(data);
            db.SaveChanges();
            return Created();
        }
    }
}
