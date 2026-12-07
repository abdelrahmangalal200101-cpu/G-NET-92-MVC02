using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices.JavaScript;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    [Route("Shop")]
    public class ProductsController : Controller
    {
        [HttpGet("All")]
        public IActionResult GetProducts()
        {
            var products = new List<Product>()
            {
                new Product (1 , "Iphone 18" , 14519m , "SmartPhones"),
                new Product (2 , "Lenovo Laptop" , 50000m , "Electronics")

            };

            return Json(products);
        }

        [HttpGet("details/{id:int}")]
        public IActionResult GetProductById(int id)
        {
            return Json(new Product(4, "Keyboard", 150, "Electronics"));
        }

        [HttpGet("details/{name:alpha}")]
        public IActionResult GetProductByName(string name)
        {
            return Json(new Product(7, "Mouse", 99, "Electronics"));
        }

        [HttpGet("search")]
        public IActionResult Search(int id, string name)
        {
            return Json(new { Message = "Simple Binding", Id = id, Name = name });
        }

        [HttpGet("getItem/{id:int}")]
        public IActionResult GetItem([FromRoute] int id, [FromQuery] string name)
        {
            return Json(new { Message = "Explicit Binding", Id = id, Name = name });
        }

        [HttpGet("GetItemByPrice")]
        public IActionResult GetItemByPrice (Searching search) 
        {
            return Json(new { Id = search.Id , Name = search.Name , Price = search.minPrice});
        }

        [HttpGet("Page")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
