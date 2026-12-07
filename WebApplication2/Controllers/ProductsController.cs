using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices.JavaScript;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class ProductsController : Controller
    {
        public IActionResult GetProducts()
        {
            var products = new List<Product>()
            {
                new Product (1 , "Iphone 18" , 14519m , "SmartPhones"),
                new Product (2 , "Lenovo Laptop" , 50000m , "Electronics")

            };

            return Json(products);
        }
    }
}
