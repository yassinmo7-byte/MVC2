using Assignment21.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Assignment21.Controllers
{
//    [Authorize] // only authorized can access 
//    [AllowAnonymous] // unAuthorized can access // default
    public class ProductsController : Controller
    {
        #region Done
        //public string Index()
        //{
        //    return "Hello!";
        //}

        //public string Index()
        //{
        //    return "<h1>Hello, World!</h1>"; // text/plain + 200 OK
        //}

        //public ContentResult Index()
        //{
        //    return new ContentResult
        //    {
        //        Content = "<h1>Hello, World!</h1>",
        //        ContentType = "text/html", // text/html + 200 OK
        //        //StatusCode = 5000 // text/html + 5000
        //    };
        //}

        //[NonAction]
        //public int Helper()
        //{
        //    return 21; // can't be reached from browser // No webpage was found for the web address: https://localhost:7026/products/Helper
        //}

        //public ContentResult Index()
        //{
        //    return Content("<h2>Hello Content</h2>","text/html");
        //}

        //public ViewResult Index()
        //{
        //    return View(); // InvalidOperationException: The view 'Index' was not found. The following locations were searched: /Views/Products/Index.cshtml
        //                   //                                                                                                   /Views/Shared/Index.cshtml
        //}

        //public JsonResult GetProducts()
        //{
        //    var products = new List<Product>() { new Product {Id = 1, Name = "Laptop" },
        //                                         new Product {Id = 2, Name = "keyboard" }};
        //    return Json(products); // application/json + 200 OK
        //}

        //public BadRequestResult GetProductById(int Id)
        //{
        //    return BadRequest(); // This page isn’t working right now + 400 Bad Request
        //}

        //public ActionResult GetProductById(int Id)
        //{
        //    if (Id < 0)
        //        return BadRequest(); // negative id --> This page isn’t working right now + 400 Bad Request
        //    else if (Id == 0)
        //        return RedirectToAction(nameof(Index)); // default id = 0 
        //    else if (Id > 100)
        //        return NotFound(); // id more than 100 --> No webpage was found for the web address: https://localhost:7026/Products/GetProductById/102 + 404 Not Found
        //    else
        //        return Json(new Product { Id = 5, Name = "Laptop" }); // id more than 0 and less than or equal 100 --> {"id":5,"name":"Laptop"} + 200 OK (application/json)
        //}

        //public IActionResult RedirectToGoogle()
        //{
        //    return Redirect("https://www.google.com"); // 302 Found + Location: https://www.google.com
        //}

        //public IActionResult DownloadFile()
        //{
        //    var file = System.IO.File.ReadAllBytes("wwwroot/PDF/EF_Core_Assignment_4.pdf");
        //    return File(file, "application/pdf", "EF_Core_Assignment04.pdf"); // 200 OK + application/pdf
        //}
        #endregion

        public ViewResult Index()
        {
            return View(); // after creating view the page become reachable
        }


    }
}
