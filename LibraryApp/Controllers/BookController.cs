using BusinessLayer.Concrete;
using DataAccessLayer.EntitiyFramework;
using EntitiyLayer.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;

namespace LibraryApp.Controllers
{
    public class BookController : Controller
    {
        

        BookManager bookManager = new BookManager(new EfBookDal());
        BookLoanManager bookLoanManager = new BookLoanManager(new EfBookLoanDal());
        BookReviewManager bookReviewManager = new BookReviewManager(new EfBookReviewDal());
        CommentManager commentManager = new CommentManager(new EfCommentDal());
        WriterManager writerManager = new WriterManager(new EfWriterDal());
        [AllowAnonymous]
        public IActionResult Index(int id)
        {
            var book = bookManager.TGetByID(id);

            var loan = bookLoanManager.TGetList().FirstOrDefault(x => x.BookId == id);
            var review = bookReviewManager.TGetList().FirstOrDefault(x => x.BookID == id);
            var comments = commentManager.TGetList().Where(x => x.BookReviewID == review.BookReviewID).ToList();
            

            ViewBag.IsAvailable = book.IsAvailable ? "Ödünç alınabilir." : "Ödünç alınmaya müsait değil.";
            ViewBag.ReturnDate = loan?.ReturnTime.ToString("dd.MM.yyyy") ?? "-";
            ViewBag.Rating = review?.Rating ?? 0.0;
            ViewBag.Comments = comments;
            return View(book);
        }

        [HttpPost]
        public IActionResult Update(int id, int bookId)
        {
            var yorum = commentManager.TGetByID(id);
            if (yorum != null)
            {
                yorum.Report = true;
                commentManager.Update(yorum);
                
            }
            return RedirectToAction("Index", new { id = bookId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddComment(int bookId, string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                TempData["CommentError"] = "Yorum boş olamaz.";
                return RedirectToAction("Index", new { id = bookId });
            }

            // 1. Oturumlu yazarı bul (ASP.NET Identity yoksa NameIdentifier yerine e-posta da kullanılabilir)
            var email = User.Identity.Name;
            var writer = writerManager
                             .TGetList()
                             .FirstOrDefault(w => w.EMail == email);
            if (writer == null)
            {
                TempData["CommentError"] = "Yorum yapmak için giriş yapmalısınız.";
                return RedirectToAction("Index", new { id = bookId });
            }

            // 2. İncelemesini aldığımız BookReviewID
            var review = bookReviewManager
                             .TGetList()
                             .FirstOrDefault(r => r.BookID == bookId);
            if (review == null)
            {
                TempData["CommentError"] = "Bu kitaba ait inceleme bulunamadı.";
                return RedirectToAction("Index", new { id = bookId });
            }

            // 3. Comment nesnesini doldurup kaydet
            var comment = new Comment
            {
                BookReviewID = review.BookReviewID,
                WriterID = writer.WriterID,
                Content = content,
                CreatedAt = DateTime.Now
            };
            commentManager.TAdd(comment);

            TempData["CommentSuccess"] = "Yorumunuz başarıyla eklendi.";
            return RedirectToAction("Index", new { id = bookId });
        }
    }
}
