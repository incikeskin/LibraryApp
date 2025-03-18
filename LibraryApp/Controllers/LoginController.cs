using Microsoft.AspNetCore.Mvc;

namespace LibraryApp.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
