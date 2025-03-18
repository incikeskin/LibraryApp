using Microsoft.AspNetCore.Mvc;

namespace LibraryApp.Controllers
{
    public class RegisterController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
