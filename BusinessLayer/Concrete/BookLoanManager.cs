using BusinessLayer.Abstract;
using DataAccessLayer.Abstract;
using DataAccessLayer.EntitiyFramework;
using EntitiyLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Concrete
{
    public class BookLoanManager : IBookLoanService
    {
        IBookLoanDal _bookLoanDal;

        public BookLoanManager(IBookLoanDal bookLoanDal)
        {
            _bookLoanDal = bookLoanDal;
        }
        public List<BookLoan> GetBookLoansWithBookAndWriter()
        {
            return _bookLoanDal.GetBookLoansWithBookAndWriter();
        }

        public void TAdd(BookLoan t)
        {
            _bookLoanDal.Insert(t);
        }

        public void TDelete(BookLoan t)
        {
            _bookLoanDal.Delete(t);
        }

        public BookLoan TGetByID(int id)
        {
            return _bookLoanDal.GetByID(id);
        }

        public List<BookLoan> TGetList()
        {
            return _bookLoanDal.GetList();
        }

        public void Update(BookLoan t)
        {
            _bookLoanDal.Update(t);
        }
    }
}
