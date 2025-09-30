using BusinessLayer.Concrete;
using DataAccessLayer.EntitiyFramework;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace LibraryApp.Controllers
{
    public class YorumController : Controller
    {
        CommentManager cm = new CommentManager(new EfCommentDal());
        public IActionResult Index()
        {
            ViewBag.ReportedComments = cm.TGetList().Where(x => x.Report == true).ToList();
            ViewBag.AllComments = cm.TGetList();
            return View();
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var book = cm.TGetByID(id);
            cm.TDelete(book);
            return RedirectToAction("Index");
        }
    }
}
