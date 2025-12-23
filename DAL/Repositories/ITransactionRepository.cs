// DAL/Repositories/ITransactionRepository.cs
using FreelancePlatform.DAL.Entities;
using System.Collections.Generic;

namespace FreelancePlatform.DAL.Repositories
{
    public interface ITransactionRepository
    {
        // Базовые CRUD операции
        Transaction Get(int id);
        IEnumerable<Transaction> GetAll();
        void Add(Transaction transaction);
        void Update(Transaction transaction);
        void Delete(int id);

        // Специальные методы
        IEnumerable<Transaction> GetByUserId(int userId);
        IEnumerable<Transaction> GetRecentTransactions(int count);
        decimal GetUserTotalBalance(int userId);
    }
}