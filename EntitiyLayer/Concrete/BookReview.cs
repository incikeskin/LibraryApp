using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace EntitiyLayer.Concrete
{
    public class BookReview
    {
        [Key]
        public int BookReviewID { get; set; }
        public int BookID { get; set; }
        public Book Book { get; set; }
        public double Rating { get; set; }

        public ICollection<Comment> Comments { get; set; }
    }
}
