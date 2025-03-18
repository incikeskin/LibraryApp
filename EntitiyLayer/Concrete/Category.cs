using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace EntitiyLayer.Concrete
{
    public class Category
    {
        [Key]

        public int CategoryID { get; set; }
        public string Name { get; set; }

        public List<Book> Books { get; set; } = new List<Book>();// bir category birden çok kitaba sahip olabilir



    }
}
