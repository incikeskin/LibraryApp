using Microsoft.AspNetCore.Mvc;

namespace LibraryApp.Controllers
{
    public class DefaultController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
