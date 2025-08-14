using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLib.Interfaces
{
    public interface IRepo<T> where T : class
    {
        bool Create(T model);
        IEnumerable<T> GetAll();
        void Delete(int Id);
        ContactModel GetById(int id);
        bool Update(int id,  T model);
    }
}
