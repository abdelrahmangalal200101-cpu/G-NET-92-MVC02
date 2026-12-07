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
    }
}
