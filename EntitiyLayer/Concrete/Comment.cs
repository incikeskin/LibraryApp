using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntitiyLayer.Concrete
{
    public class Comment
    {
        [Key]
        public int CommentID { get; set; }

        // Hangi review'a ait olduğu
        public int BookReviewID { get; set; }
        public BookReview BookReview { get; set; }

        // Yorumu yapan kişi
        public int WriterID { get; set; }
        public Writers Writer { get; set; }

        [Required]
        public string Content { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Yeni eklenecek özellik
        public bool Report { get; set; } = false; // Varsayılan değeri false
    }
}
