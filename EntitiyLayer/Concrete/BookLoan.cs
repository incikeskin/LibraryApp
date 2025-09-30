using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace EntitiyLayer.Concrete
{
    public class BookLoan
    {
        [Key]
        public int BookLoanId { get; set; }

        public int BookId { get; set; }
        public Book Book { get; set; }

        public int WriterID { get; set; }
        public Writers Writer { get; set; }
        public DateTime LoanTime { get; set; }
        public DateTime ReturnTime { get; set; }
    }
}
