using DataAccessLayer.Abstract;
using DataAccessLayer.Concrete;
using DataAccessLayer.Repository;
using EntitiyLayer.Concrete;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.EntitiyFramework
{
    public class EfBookLoanDal: GenericRepository<BookLoan>, IBookLoanDal
    {
        public List<BookLoan> GetBookLoansWithBookAndWriter()
        {
            using (var context = new Context())
            {
                return context.BookLoans
                              .Include(x => x.Book)
                              .Include(x => x.Writer)
                              .ToList();
            }
        }
    }
}
