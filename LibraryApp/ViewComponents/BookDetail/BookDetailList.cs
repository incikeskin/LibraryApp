using BusinessLayer.Concrete;
using DataAccessLayer.EntitiyFramework;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApp.ViewComponents.BookDetail
{
    public class BookDetailList: ViewComponent
    {
        BookManager bookManager = new BookManager(
            new EfBookDal());
        public IViewComponentResult Invoke()
        {
            var values = bookManager.TGetList();
            return View(values);
        }
    }
}
