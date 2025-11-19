using Microsoft.AspNetCore.Mvc;

namespace ProjectMvc01.Controllers
{
    public class HomeController : Controller
    {
        // This Controller return view [HTML]
        // In Orginal this controller return RazorPage [Html + c#]
        // For Each Controller We Make Folder For This Controller In Views Folder
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult AboutUs()
        {
            return View();
        }
        public IActionResult ContactUs()
        {
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }
    }
}
