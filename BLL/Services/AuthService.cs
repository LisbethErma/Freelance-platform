using FreelancePlatform.BLL.DTO;
using FreelancePlatform.DAL.Entities;
using FreelancePlatform.DAL.Repositories;

namespace FreelancePlatform.BLL.Services
{
    public class AuthService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AuthService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public UserDTO Authenticate(string username, string password, int role)
        {
            var user = _unitOfWork.Users.Authenticate(username, password);

            if (user == null || (int)user.Role != role)
                return null;

            return new UserDTO
            {
                Id = user.Id,
                Username = user.Username,
                FullName = user.FullName,
                Email = user.Email,
                Role = ((int)user.Role).ToString(),
                
                Rating = user.Rating,
                PortfolioLink = user.PortfolioLink
            };
        }
    }
}
