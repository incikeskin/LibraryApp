using BusinessLayer.Concrete;
using DataAccessLayer.EntitiyFramework;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace LibraryApp.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            BookManager bookManager = new BookManager(new EfBookDal());
            CategoryManager categoryManager = new CategoryManager(new EfCategoryDal());
            var books = bookManager.TGetList();

            ViewBag.MostReadBooks = books.Where(b => b.Rating > 4.5).ToList();
            ViewBag.LeastReadBooks = books.Where(b => b.Rating <= 3.0).ToList();

            return View();
        }
    }
}
