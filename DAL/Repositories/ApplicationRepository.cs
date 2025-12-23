using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using FreelancePlatform.DAL.Entities;

namespace FreelancePlatform.DAL.Repositories
{
    public class ApplicationRepository : Repository<Application>, IApplicationRepository
    {
        private readonly FreelancePlatformDbContext _context;

        public ApplicationRepository(FreelancePlatformDbContext context) : base(context)
        {
            _context = context;
        }

        public IEnumerable<Application> GetByFreelancerId(int freelancerId)
        {
            return _context.Applications
                .Where(a => a.FreelancerId == freelancerId)
                .OrderByDescending(a => a.AppliedAt)
                .ToList();
        }

        public IEnumerable<Application> GetByProposedBudget(int minBudget, int maxBudget)
        {
            return _context.Applications
                .Where(a => a.ProposedBudget >= minBudget && a.ProposedBudget <= maxBudget)
                .ToList();
        }

        public IEnumerable<Application> GetByOrderId(int orderId)
        {
            return _context.Applications
                .Where(a => a.OrderId == orderId)
                .OrderByDescending(a => a.AppliedAt)
                .ToList();
        }

        public Application GetByOrderAndFreelancer(int orderId, int freelancerId)
        {
            return _context.Applications
                .FirstOrDefault(a => a.OrderId == orderId && a.FreelancerId == freelancerId);
        }

        public int GetApplicationsCount(int freelancerId)
        {
            return _context.Applications.Count(a => a.FreelancerId == freelancerId);
        }

        public IEnumerable<Application> GetApplicationsWithOrders(int freelancerId)
        {
            // Простой запрос без Include
            return _context.Applications
                .Where(a => a.FreelancerId == freelancerId)
                .OrderByDescending(a => a.AppliedAt)
                .ToList();

            
        }

        public IEnumerable<Application> GetApplicationsWithFullInfo(int freelancerId)
        {
            return _context.Applications
                .Include(a => a.Order)
                .Include(a => a.Order.Customer)
                .Where(a => a.FreelancerId == freelancerId)
                .OrderByDescending(a => a.AppliedAt)
                .ToList();
        }
    }
}