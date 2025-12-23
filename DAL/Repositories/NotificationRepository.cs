using FreelancePlatform.DAL.Entities;
using System.Data.Entity;
using System.Linq;

namespace FreelancePlatform.DAL.Repositories
{
    public class NotificationRepository : Repository<Notification>, INotificationRepository
    {
        public NotificationRepository(DbContext context) : base(context) { }
    }

    public interface INotificationRepository : IRepository<Notification>
    {
        // Можно добавить методы специфичные для уведомлений, если нужно
    }
}
