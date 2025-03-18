using Microsoft.AspNetCore.Mvc;

namespace LibraryApp.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
