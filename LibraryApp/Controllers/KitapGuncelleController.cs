using BusinessLayer.Concrete;
using DataAccessLayer.EntitiyFramework;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;

namespace LibraryApp.Controllers
{
    public class KitapGuncelleController : Controller
    {
        BookManager bm = new BookManager(new EfBookDal());
        public IActionResult Index(string title)
        {
            var books = bm.TGetList().Where(x => x.IsAvailable == false).ToList();
            if (!string.IsNullOrEmpty(title))
            {
                books = books.Where(x => x.Title.Contains(title, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            return View(books);
        }

        [HttpPost]
        public IActionResult Update(int id)
        {
            var kitap = bm.TGetByID(id);
            if (kitap != null)
            {
                kitap.IsAvailable = true;
                bm.Update(kitap);
            }
            return RedirectToAction("Index");
        }
    }
}
