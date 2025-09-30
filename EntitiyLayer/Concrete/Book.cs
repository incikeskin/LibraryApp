using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntitiyLayer.Concrete
{
    public class Book
    {
        [Key]
        public int BookID { get; set; }
        public string Title { get; set; }

        public string Author { get; set; }
        public bool IsAvailable { get; set; }
        public int StockCount { get; set; }
        public int CategoryID { get; set; }
        public double Rating { get; set; }
        public string ImgUrl { get; set; }

        public Category Category { get; set; }


    }
}
