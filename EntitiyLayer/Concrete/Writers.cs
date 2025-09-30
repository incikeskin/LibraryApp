using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntitiyLayer.Concrete
{
    
    public class Writers
    {
        [Key]
        public int WriterID { get; set; }
        public string Name { get; set; }

        public string EMail { get; set; }

        public string Password { get; set; }

    }
}
