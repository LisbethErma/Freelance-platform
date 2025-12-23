using System.Collections.Generic;
using FreelancePlatform.DAL.Entities;

namespace FreelancePlatform.DAL.Repositories
{
    public interface IApplicationRepository : IRepository<Application>
    {
        IEnumerable<Application> GetByFreelancerId(int freelancerId);
        IEnumerable<Application> GetByOrderId(int orderId);
        Application GetByOrderAndFreelancer(int orderId, int freelancerId);
        int GetApplicationsCount(int freelancerId);
        IEnumerable<Application> GetApplicationsWithOrders(int freelancerId);
    }
}