using Kurs.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Kurs.Services
{
    public class PublisherService : IDBService<Publisher, int> 
    {
        //Получение списка всех издателей 
        public async Task<List<Publisher>> get()
        {
            using var db = new AppDbContext();
            return await db.Publishers.ToListAsync();
        }

        public async Task Add(Publisher publisher)
        {
            using var db = new AppDbContext();
            // Находим максимальный ID и прибавляем 1
            var maxId = await db.Publishers.MaxAsync(p => (int?)p.PublisherId) ?? 0;
            publisher.PublisherId = maxId + 1;

            db.Publishers.Add(publisher);
            await db.SaveChangesAsync();
        }

        // Добавить издателя вместе с книгой (транзакция)
        public async Task AddWithBook(Publisher publisher, Book book)
        {
            using var db = new AppDbContext();

            var maxId = await db.Publishers.MaxAsync(p => (int?)p.PublisherId) ?? 0;
            publisher.PublisherId = maxId + 1;
            book.PublisherId = publisher.PublisherId;

            db.Publishers.Add(publisher);
            db.Books.Add(book);
            await db.SaveChangesAsync();
        }

        // Проверка: у издателя есть хотя бы одна книга?
        public async Task<bool> HasBooks(int publisherId)
        {
            using var db = new AppDbContext();
            return await db.Books.AnyAsync(b => b.PublisherId == publisherId);
        }


        public async Task Edit(Publisher publisher)
        {
            using var db = new AppDbContext();
            db.Publishers.Update(publisher);
            await db.SaveChangesAsync();
        }

        //Удаление издателя по ID
        public async Task Delete(int id)
        {
            using var db = new AppDbContext();

            // Сначала удаляем все книги этого издателя
            var books = await db.Books.Where(b => b.PublisherId == id).ToListAsync();
            db.Books.RemoveRange(books);

            // Потом удаляем издателя
            var publisher = await db.Publishers.FindAsync(id);
            if (publisher != null)
            {
                db.Publishers.Remove(publisher);
            }

            await db.SaveChangesAsync();
        }

        public async Task<Publisher> getById(int id)
        {
            using var db = new AppDbContext();
            return await db.Publishers.FindAsync(id);
        }


        
    }
}
