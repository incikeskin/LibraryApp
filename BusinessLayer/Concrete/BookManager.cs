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
    // bu generic hale getirilemez cünkü constructor metot alıyor
    public class BookManager : IBookService
        // interface bir sınıfı miras alabilmek için metotların içini doldurmalısın
        // değişiklikleri tekrar save etmene gerek yok çünkü generic repositroyde (dataAccessLayerda) zaten kaydediyorsun
        //busines layerın görevi iş kurallarını uygulamak ve veri katmanını kullanmak
    {

        IBookDal _bookDal;

        public BookManager(IBookDal bookDal)
        {
            //constructor
            _bookDal = bookDal;
        }

        public void TAdd(Book t)
        {
            _bookDal.Insert(t);
        }

        public void TDelete(Book t)
        {
            _bookDal.Delete(t);
        }

        public Book TGetByID(int id)
        {
            return _bookDal.GetByID(id);
        }

        public List<Book> TGetList()
        {
            return _bookDal.GetList();
        }

        public void Update(Book t)
        {
            _bookDal.Update(t);
        }
    }
}
