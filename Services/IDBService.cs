using Kurs.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Kurs.Services
{
    // Обобщенный шаблон для работы с базой
    public interface IDBService<T, TKey>
    {
        Task<List<T>> get();
        Task Add(T t);
        Task Edit(T t);
        Task Delete(TKey id);
        //поиск
        Task<T> getById(TKey id);
    }
}
