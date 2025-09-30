using BusinessLayer.Concrete;
using DataAccessLayer.EntitiyFramework;
using DataAccessLayer.Repository;
using EntitiyLayer.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApp.Controllers
{
    [AllowAnonymous]
    public class RegisterController : Controller
    {
        
        WriterManager wm = new WriterManager(new EfWriterDal());

        // httpget sayfa yüklenince
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // sayfada buton tetiklenince
        [HttpPost]
        public IActionResult Index(Writers p)
        {
            wm.TAdd(p);
            return RedirectToAction("Index","Default");
        }
    }
}
