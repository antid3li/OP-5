using System.Collections.Generic;

namespace InternetShop
{
    public interface IRepository<T>
    {
        void Add(T item);
        void Remove(T item);
        List<T> GetAll();
        T GetById(int id);
        void SaveData();
    }
}