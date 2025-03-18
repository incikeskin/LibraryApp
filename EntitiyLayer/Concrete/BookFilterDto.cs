using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace EntitiyLayer.Concrete
{
    public class BookFilterDto
    {
        [Key]
        public string? Title { get; set; }  // Kitap adına göre filtreleme (isteğe bağlı)
        public string? Author { get; set; } // Yazara göre filtreleme (isteğe bağlı)
        public bool SortByRating { get; set; } = false; // En yüksek puana göre sıralama
        public bool? IsAvailable { get; set; } // Müsaitlik durumuna göre filtreleme (true = sadece müsait olanlar)

        public int? CategoryId { get; set; } // Kategoriye göre filtreleme (isteğe bağlı)
    }
}
