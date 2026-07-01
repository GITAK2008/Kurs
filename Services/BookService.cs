using Kurs.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Kurs.Services
{
    public class BookService : IDBService<Book, string>
    {
        //Получение списка всех издателей 
        public async Task<List<Book>> get()
        {
            using var db = new AppDbContext();
            return await db.Books.ToListAsync();
        }

        public async Task Add(Book book)
        {
            using var db = new AppDbContext();
            db.Books.Add(book);
            await db.SaveChangesAsync();
        }

        public async Task Edit(Book book)
        {
            using var db = new AppDbContext();
            db.Books.Update(book);
            await db.SaveChangesAsync();
        }

        public async Task Delete(string id)
        {
            using var db = new AppDbContext();
            var book = await db.Books.FindAsync(id);
            if (book != null)
            {
                db.Books.Remove(book);
                await db.SaveChangesAsync();
            }
        }

        public async Task<Book> getById(string id)
        {
            using var db = new AppDbContext();
            return await db.Books.FindAsync(id);
        }
    }
}
