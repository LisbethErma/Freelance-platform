using System;

namespace FreelancePlatform.DAL.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }
        IOrderRepository Orders { get; }
        IApplicationRepository Applications { get; }
        ITransactionRepository Transactions { get; } 
        INotificationRepository Notifications { get; }
  

        int Save();

        
        void BeginTransaction();
        void CommitTransaction();
        void RollbackTransaction();

       
    }
}