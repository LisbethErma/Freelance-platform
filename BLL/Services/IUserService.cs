using System.Collections.Generic;
using FreelancePlatform.BLL.DTO;

namespace FreelancePlatform.BLL.Services
{
    public interface IUserService
    {
        UserDTO Authenticate(string username, string password);

        UserDTO Authenticate(LoginDTO loginDto);
        UserDTO GetUserById(int id);
        IEnumerable<UserDTO> GetAllFreelancers();
        IEnumerable<UserDTO> GetFilteredFreelancers(decimal? minRating, string search);
        void UpdateUser(UserDTO userDto);
        bool RegisterUser(UserDTO userDto);
    }
}
