using BusinessLayer.Concrete;
using DataAccessLayer.EntitiyFramework;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace LibraryApp.ViewComponents.Book
{
    public class BookList: ViewComponent
    {
        CategoryManager categoryManager = new CategoryManager(new EfCategoryDal());
        BookManager bookManager = new BookManager(new EfBookDal());
        public IViewComponentResult Invoke(string searchTerm = "", List<int> categoryIds = null, List<string> authorNames = null)
        {
            var books = bookManager.TGetList();
            if (!string.IsNullOrEmpty(searchTerm))
            {
                books = books.Where(x =>
                    x.Title.Contains(searchTerm) ||
                    x.Author.Contains(searchTerm) ||
                    x.Category.Name.Contains(searchTerm)  // burayı Category yaptın ya düzeldi
                ).ToList();
            }

            if (categoryIds != null && categoryIds.Any())
            {
                books = books.Where(x => categoryIds.Contains(x.CategoryID)).ToList();
            }

            if (authorNames != null && authorNames.Any())
            {
                books = books.Where(x => authorNames.Contains(x.Author)).ToList();
            }
            return View(books);
        }

    }
}
