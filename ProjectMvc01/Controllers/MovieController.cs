using Microsoft.AspNetCore.Mvc;
using ProjectMvc01.Models;

namespace ProjectMvc01.Controllers
{
    public class MovieController : Controller
    {
        #region Demo
        // in Controller class action methods are created
        // Actions : Is A public non-static method in controller class
        // non-static : we just use it through object of class
        // Actions : Have Special Return Types
        // All Of The Action Return Types Inherit From ActionResult Class


        //// First Action [Get Movie]

        //public string GetMovie(int id)
        //{
        //    return $"Get Movie With Id :{id}";
        //}

        //public string AddMovie(int id)
        //{
        //    return $"Add Movie With Id : {id}";
        //}

        /// Try Types of Action Results
        /// ContentResult
        //public ContentResult GetMovie(int id)
        //{
        //    var ContentResult = new ContentResult() // Create Object From ContentResult Class
        //    {
        //        Content = $"Get Movie With Id :{id}" ,
        //        ContentType = "text/html", // set content type
        //        StatusCode = 200 // set status code [Succesfull]
        //    };
        //    return ContentResult; 
        //}

        //public ContentResult GetMovie(int id)
        //{
        //    var ContentResult = new ContentResult() // Create Object From ContentResult Class
        //    {
        //        Content = $"Get Movie With Id :{id}",
        //        ContentType = "object/pdf", // set content type // here will be download pdf file
        //        StatusCode = 200 // set status code [Succesfull]
        //    };
        //    return ContentResult;
        //}

        /// RedirectResult
        //public RedirectResult GetMovie(int id)
        //{
        //    // Redirect To Another Action
        //    var RedirectResult = new RedirectResult("https://www.google.com/");
        //    return RedirectResult;
        //}

        /// RedirectToActionResult
        //public RedirectToActionResult GetMovie(int id)
        //{
        //    // Redirect To Another Action
        //    var RedirectToActionResult = new RedirectToActionResult("AddMovie", "Movie", new { id = 133 });
        //    return RedirectToActionResult;
        //}

        //public string AddMovie(int id)
        //{
        //    return $"Add Movie With Id : {id}";
        //}

        // IActionResult 

        //[ActionName("GetMovie")]
        //[HttpGet]
        //public IActionResult GetMovieById(int id)
        //{
        //    if (id == 1)
        //    {
        //        // Helper Method From Controller Class
        //        return Content($"Get Movie With Id :{id}", "text/html");
        //    }
        //    else if (id == 2)
        //    {
        //        return Content($"Get Movie With Id :{id}", "object/pdf");
        //    }
        //    else if (id == 3)
        //    {
        //        return Redirect("https://www.google.com/");
        //    }
        //    else
        //    {
        //        return RedirectToAction("AddMovie", "Movie", new { id = 133 });
        //    }
        //}

        /// Actions Parameters Binding  
        /// Binding : "ربط اسم الدالة (method name) بالكود الحقيقي اللي المفروض يتنفذ منها."
        // MVC بيقدر يعمل binding للقيم من كذا مصدر 👇 
        //  1. Form
        //  2. Segment
        //  3. Query Params
        //  4. Files  

        //public IActionResult GetMovie(Movie movie)
        //{
        //    return Content($"Get Movie With Id :{movie.Id} , Name : {movie.Name}" , "text/html"); // Binding From Segment
        //}
        #endregion



    }
}
