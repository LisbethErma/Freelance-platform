// DAL/Repositories/UnitOfWork.cs
using FreelancePlatform.DAL;
using System;
using System.Data.Entity;

namespace FreelancePlatform.DAL.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly FreelancePlatformDbContext _context;
        private IUserRepository _users;
        private IOrderRepository _orders;
        private IApplicationRepository _applications;
        private ITransactionRepository _transactions;
        private DbContextTransaction _transaction;
        private INotificationRepository _notifications;

        public INotificationRepository Notifications => _notifications ??= new NotificationRepository(_context);
        public UnitOfWork(FreelancePlatformDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public IUserRepository Users => _users ??= new UserRepository(_context);
        public IOrderRepository Orders => _orders ??= new OrderRepository(_context);
        public IApplicationRepository Applications => _applications ??= new ApplicationRepository(_context);
        public ITransactionRepository Transactions => _transactions ??= new TransactionRepository(_context);
        
        public int Save()
        {
            try
            {
                
                int changes = _context.SaveChanges();
                
                return changes;
            }
            catch (Exception ex)
            {
               
                
                throw;
            }
        }

        public void BeginTransaction()
        {
            _transaction = _context.Database.BeginTransaction();
          
        }

        public void CommitTransaction()
        {
            try
            {
                _transaction?.Commit();
                
            }
            catch (Exception ex)
            {
               
                throw;
            }
            finally
            {
                _transaction?.Dispose();
                _transaction = null;
            }
        }

        public void RollbackTransaction()
        {
            try
            {
                _transaction?.Rollback();
                
            }
            catch (Exception ex)
            {
            
                throw;
            }
            finally
            {
                _transaction?.Dispose();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context?.Dispose();
        }
    }
}