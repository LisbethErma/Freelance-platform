// DAL/Repositories/TransactionRepository.cs
using FreelancePlatform.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FreelancePlatform.DAL.Repositories
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly FreelancePlatformDbContext _context;

        public TransactionRepository(FreelancePlatformDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public Transaction Get(int id)
        {
            return _context.Transactions.Find(id);
        }

        public IEnumerable<Transaction> GetAll()
        {
            return _context.Transactions.ToList();
        }

        public IEnumerable<Transaction> GetByUserId(int userId)
        {
            return _context.Transactions
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.CreatedAt)
                .ToList();
        }

        public IEnumerable<Transaction> GetRecentTransactions(int count)
        {
            return _context.Transactions
                .OrderByDescending(t => t.CreatedAt)
                .Take(count)
                .ToList();
        }

        public decimal GetUserTotalBalance(int userId)
        {
            var balance = _context.Transactions
                .Where(t => t.UserId == userId)
                .Sum(t => (decimal?)t.Amount) ?? 0;

            return balance / 100m; // Конвертируем копейки в рубли
        }

        public void Add(Transaction transaction)
        {
            if (transaction == null)
                throw new ArgumentNullException(nameof(transaction));

            _context.Transactions.Add(transaction);
        }

        public void Update(Transaction transaction)
        {
            if (transaction == null)
                throw new ArgumentNullException(nameof(transaction));

            var existing = _context.Transactions.Find(transaction.Id);
            if (existing != null)
            {
                _context.Entry(existing).CurrentValues.SetValues(transaction);
            }
        }

        public void Delete(int id)
        {
            var transaction = _context.Transactions.Find(id);
            if (transaction != null)
            {
                _context.Transactions.Remove(transaction);
            }
        }
    }
}