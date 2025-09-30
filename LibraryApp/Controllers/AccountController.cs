using BusinessLayer.Concrete;
using DataAccessLayer.Concrete;
using DataAccessLayer.EntitiyFramework;
using EntitiyLayer.Concrete;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryApp.Controllers
{
    public class AccountController : Controller
    {
        BookManager bookManager = new BookManager(new EfBookDal());
        BookLoanManager bookLoanManager = new BookLoanManager(new EfBookLoanDal());
        [Authorize]
        public IActionResult Index()
        {
            var usermail = User.Identity.Name;
            ViewBag.v = usermail;
            Context c = new Context();
            var writerName = c.Writerses.Where(x => x.EMail == usermail).Select(y => y.Name).FirstOrDefault();
            ViewBag.v2 = writerName;
            var writer = c.Writerses.FirstOrDefault(x => x.EMail == usermail);

            var userLoans = bookLoanManager.GetBookLoansWithBookAndWriter()
                                   .Where(x => x.WriterID == writer.WriterID)
                                   .OrderByDescending(x => x.LoanTime)
                                   .Take(5) // sadece son 5 kayıt
                                   .ToList();

            return View(userLoans);
        }


        // Çıkış yap işlemi
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction("Index", "Default"); // Çıkış yaptıktan sonra ana sayfaya yönlendir
        }
    }
}
