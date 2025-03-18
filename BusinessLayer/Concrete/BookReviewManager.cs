using BusinessLayer.Abstract;
using DataAccessLayer.Abstract;
using EntitiyLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Concrete
{
    public class BookReviewManager : IBookReviewService
    {
        IBookReviewDal _bookReviewDal;

        public BookReviewManager(IBookReviewDal bookReviewDal)
        {
            _bookReviewDal = bookReviewDal;
        }

        public void TAdd(BookReview t)
        {
            _bookReviewDal.Insert(t);
        }

        public void TDelete(BookReview t)
        {
            _bookReviewDal.Delete(t);
        }

        public BookReview TGetByID(int id)
        {
            return _bookReviewDal.GetByID(id);
        }

        public List<BookReview> TGetList()
        {
            return _bookReviewDal.GetList();
        }

        public void Update(BookReview t)
        {
            _bookReviewDal.Update(t);
        }
    }
}
