using Microsoft.AspNetCore.Mvc;

namespace MVCBasics.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index(string product, int cid)
        {
            ViewBag.Product = product;
            ViewBag.Cid = cid;
            return View();
        }
    }
}
