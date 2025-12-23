using System.Collections.Generic;
using FreelancePlatform.DAL.Entities;

namespace FreelancePlatform.DAL.Repositories
{
    public interface IUserRepository : IRepository<User>
    {
        User GetByUsername(string username);
        IEnumerable<User> GetFreelancers();
        IEnumerable<User> GetCustomers();
        IEnumerable<User> GetFilteredFreelancers(decimal? minRating, string search);
        User Authenticate(string username, string password);
    }
}
