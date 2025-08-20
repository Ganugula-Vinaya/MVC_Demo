using Microsoft.AspNetCore.Mvc;
using MVC_Demo.Models;
namespace MVC_Demo.Controllers
{
    public class ProductsController : Controller
    {//controllers are resposible for handling user requests and returning response
        
        //get: /Products/Index
        public IActionResult Index()
        {
            var products = new List<Product>
            {
                new Product {Id=1, Name = "Laptop", Price = 999.00M},
                new Product {Id=2, Name = "Phone", Price = 888.00M},
                new Product {Id=3, Name = "Tv", Price = 777.00M}
            };
            return View(products);
        }


        //Get: /Products/Create (Displaying form)
        public IActionResult Create()
        {
            return View();//returns the view for creating a new product via form
        }


        //POST: /Products/Create (Handling form submission)
        [HttpPost]
        public IActionResult Create(Product product)
        {
            if (ModelState.IsValid) //checking the validation rule
            {
                //saving to database
                return RedirectToAction("Index");
                //redirecting to Index action after successfully creation
            }
            return View(product);
            //showing the form again with validation errors
        }
    }
}
