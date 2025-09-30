using BusinessLayer.Concrete;
using DataAccessLayer.EntitiyFramework;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace LibraryApp.Controllers
{
    public class DefaultController : Controller
    {
        [AllowAnonymous]
        public IActionResult Index(List<int>? selectedCategories, List<string>? selectedAuthors)
        {
            BookManager bookManager = new BookManager(new EfBookDal());
            CategoryManager categoryManager = new CategoryManager(new EfCategoryDal());
            var books = bookManager.TGetList();
            if (selectedCategories != null && selectedCategories.Any())
            {
                books = books.Where(x => selectedCategories.Contains(x.CategoryID)).ToList();
            }

            if (selectedAuthors != null && selectedAuthors.Any())
            {
                books = books.Where(x => selectedAuthors.Contains(x.Author)).ToList();
            }
            return View(books);
        }
        
    }
}
