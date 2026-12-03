using System.Collections.Generic;

namespace Rizzort.Data
{
    // The four database operations every repository supports.
    public interface IRepository<T>
    {
        int Add(T item);
        T GetById(int id);
        IList<T> GetAll();
        bool Update(T item);
        bool Delete(int id);
    }
}
