using FreelancePlatform.DAL.Repositories;
using FreelancePlatform.DAL.Entities;

public interface INotificationRepository : IRepository<Notification>
{
    void Delete(Notification entity);
    void Delete(int id);
}
