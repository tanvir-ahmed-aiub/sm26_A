using BLL.DTOs;
using BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace App.Controllers
{
    public class ProductController : Controller
    {
        ProductService productService;
        CategoryService categoryService;
        public ProductController(ProductService productService, CategoryService categoryService) {
            this.productService = productService;
            this.categoryService = categoryService;
        }
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Categories = categoryService.Get();
            return View(new ProductDTO());
        }
        [HttpPost]
        public IActionResult Create(ProductDTO productDTO) {
            if (ModelState.IsValid) { 
                var res = productService.Create(productDTO);
                if (res == true) {
                    TempData["Msg"] = "Product Created Successfully";
                    return RedirectToAction("Index");
                }
                
            }
            ViewBag.Categories = categoryService.Get();
            return View(productDTO);
        }
        public IActionResult Index() { 
            var data = productService.Get();
            return View(data);
        }
        [HttpGet]
        public IActionResult Update(int id) { 
            var data = productService.Get(id);
            ViewBag.Categories = categoryService.Get();
            return View(data);
        }
        [HttpPost]
        public IActionResult Update(ProductDTO productDTO) {
            if (ModelState.IsValid) { 
                var res =productService.Update(productDTO);
                if (res == true) {
                    TempData["Msg"] = "Product Updated Successfully";
                    return RedirectToAction("Index");
                }

            }
            ViewBag.Categories = categoryService.Get();
            return View(productDTO);
        }
        [HttpGet]
        public IActionResult Delete(int id) {
            var data = productService.Get(id);
            return View(data);
        }
        [HttpPost]
        public IActionResult Delete(int id, string Decison)
        {
            if (Decison.Equals("Yes")) { 
                productService.Delete(id);
            }
            return RedirectToAction("Index");
        }
    }
}
