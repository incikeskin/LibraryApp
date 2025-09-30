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
    public class WriterManager : IWriterService
    {
        IWriterDal _writerDal;

        public WriterManager(IWriterDal writerDal)
        {
            //constructor
            _writerDal = writerDal;
        }
        public void TAdd(Writers t)
        {
            _writerDal.Insert(t);
        }

        public void TDelete(Writers t)
        {
            _writerDal.Delete(t);
        }

        public Writers TGetByID(int id)
        {
            return _writerDal.GetByID(id);
        }

        public List<Writers> TGetList()
        {
            return _writerDal.GetList();
        }

        public void Update(Writers t)
        {
            _writerDal.Update(t);
        }
    }
}
