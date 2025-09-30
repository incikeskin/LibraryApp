using BusinessLayer.Concrete;
using DataAccessLayer.EntitiyFramework;
using EntitiyLayer.Concrete;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;

namespace LibraryApp.Controllers
{
    public class KitapEkleController : Controller
    {
        BookManager bm = new BookManager(new EfBookDal());
        public IActionResult Index(string title)
        {
            var books = bm.TGetList();
            if (!string.IsNullOrEmpty(title))
            {
                books = books.Where(x => x.Title.Contains(title, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            return View(books);
        }

        [HttpPost]
        public IActionResult Add(Book book)
        {
            book.IsAvailable = true;
            book.Rating = 0;
            bm.TAdd(book);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var book = bm.TGetByID(id);
            bm.TDelete(book);
            return RedirectToAction("Index");
        }
    }
}
