using BusinessLayer.Concrete;
using DataAccessLayer.EntitiyFramework;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;

namespace LibraryApp.Controllers
{
    public class KullaniciIslemController : Controller
    {
        WriterManager wm = new WriterManager(new EfWriterDal());
        public IActionResult Index(string email)
        {
            
            var bilgiler = wm.TGetList();
            if (!string.IsNullOrEmpty(email))
            {
                bilgiler = bilgiler.Where(x => x.EMail.Contains(email, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            return View(bilgiler);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var writer = wm.TGetByID(id);
            if (writer != null)
            {
                wm.TDelete(writer);
            }

            return RedirectToAction("Index");
        }
    }
}
