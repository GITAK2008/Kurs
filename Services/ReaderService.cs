using Kurs.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Kurs.Services
{
    public class ReaderService : IDBService<Reader, int>
    {
        public async Task<List<Reader>> get()
        {
            using var db = new AppDbContext();
            return await db.Readers.ToListAsync();
        }

        public async Task Add(Reader reader)
        {
            using var db = new AppDbContext();

            var maxId = await db.Readers.MaxAsync(r => (int?)r.ReaderId) ?? 0;
            reader.ReaderId = maxId + 1;

            db.Readers.Add(reader);
            await db.SaveChangesAsync();
        }

        public async Task Edit(Reader reader)
        {
            using var db = new AppDbContext();
            db.Readers.Update(reader);
            await db.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            using var db = new AppDbContext();
            var reader = await db.Readers.FindAsync(id);
            if (reader != null)
            {
                db.Readers.Remove(reader);
                await db.SaveChangesAsync();
            }
        }

        public async Task<Reader> getById(int id)
        {
            using var db = new AppDbContext();
            return await db.Readers.FindAsync(id);
        }

        public async Task<bool> HasLoans(int readerId)
        {
            using var db = new AppDbContext();
            return await db.Loans.AnyAsync(l => l.ReaderId == readerId);
        }
    }
}