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
    public class BookFilterDtoManager : IBookFilterDtoService
    {
        IBookFilterDtoDal _bookFilterDtoDal;

        public BookFilterDtoManager(IBookFilterDtoDal bookFilterDtoDal)
        {
            _bookFilterDtoDal = bookFilterDtoDal;
        }

        public void TAdd(BookFilterDto t)
        {
            _bookFilterDtoDal.Insert(t);
        }

        public void TDelete(BookFilterDto t)
        {
            _bookFilterDtoDal.Delete(t);
        }

        public BookFilterDto TGetByID(int id)
        {
            return _bookFilterDtoDal.GetByID(id);
        }

        public List<BookFilterDto> TGetList()
        {
            return _bookFilterDtoDal.GetList();
        }

        public void Update(BookFilterDto t)
        {
            _bookFilterDtoDal.Update(t);
        }
    }
}
