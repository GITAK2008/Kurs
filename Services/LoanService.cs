using Kurs.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Kurs.Services
{
    public class LoanService : IDBService<Loan, int>
    {
        public async Task<List<Loan>> get()
        {
            using var db = new AppDbContext();
            return await db.Loans.ToListAsync();
        }

        public async Task Add(Loan loan)
        {
            using var db = new AppDbContext();

            var maxId = await db.Loans.MaxAsync(l => (int?)l.LoanId) ?? 0;
            loan.LoanId = maxId + 1;

            db.Loans.Add(loan);
            await db.SaveChangesAsync();
        }

        public async Task Edit(Loan loan)
        {
            using var db = new AppDbContext();
            db.Loans.Update(loan);
            await db.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            using var db = new AppDbContext();
            var loan = await db.Loans.FindAsync(id);
            if (loan != null)
            {
                db.Loans.Remove(loan);
                await db.SaveChangesAsync();
            }
        }

        public async Task<Loan> getById(int id)
        {
            using var db = new AppDbContext();
            return await db.Loans.FindAsync(id);
        }
    }
}