using System;
using System.Collections.Generic;
using System.Linq;
using FreelancePlatform.BLL.DTO;
using FreelancePlatform.DAL.Entities;
using FreelancePlatform.DAL.Repositories;

namespace FreelancePlatform.BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public UserDTO Authenticate(string username, string password)
        {
            var user = _unitOfWork.Users.Authenticate(username, password);
            return user == null ? null : MapToDTO(user);
        }

        public UserDTO Authenticate(LoginDTO loginDto)
        {
            return Authenticate(loginDto.Username, loginDto.Password);
        }

        public UserDTO GetUserById(int id)
        {
            var user = _unitOfWork.Users.Get(id);
            return user == null ? null : MapToDTO(user);
        }

        public IEnumerable<UserDTO> GetAllFreelancers()
        {
            var freelancers = _unitOfWork.Users.GetFreelancers();
            return freelancers?.Select(MapToDTO) ?? new List<UserDTO>();
        }

        public IEnumerable<UserDTO> GetFilteredFreelancers(decimal? minRating, string search)
        {
            return _unitOfWork.Users.GetFilteredFreelancers(minRating, search)?.Select(MapToDTO) ?? new List<UserDTO>();
        }

        public void UpdateUser(UserDTO userDto)
        {
            var user = _unitOfWork.Users.Get(userDto.Id);
            if (user == null)
            {
                Console.WriteLine($"Ошибка: пользователь с ID {userDto.Id} не найден");
                return;
            }

            Console.WriteLine($"Обновление пользователя {user.Id}:");
            Console.WriteLine($"  FullName: '{user.FullName}' -> '{userDto.FullName}'");
            Console.WriteLine($"  Email: '{user.Email}' -> '{userDto.Email}'");
            Console.WriteLine($"  Description: '{user.Description}' -> '{userDto.Description}'");
            Console.WriteLine($"  PortfolioLink: '{user.PortfolioLink}' -> '{userDto.PortfolioLink}'");

            // Обновляем только редактируемые поля
            user.FullName = userDto.FullName;
            user.Email = userDto.Email;
            user.Description = userDto.Description;
            user.PortfolioLink = userDto.PortfolioLink;

            // Обновляем LastActivity при редактировании
            user.LastActivity = DateTime.Now;

            try
            {
                _unitOfWork.Users.Update(user);
                int changes = _unitOfWork.Save();

                Console.WriteLine($"Изменения сохранены. Количество измененных записей: {changes}");

                if (changes == 0)
                {
                    Console.WriteLine("ВНИМАНИЕ: Не было сохранено ни одного изменения!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при сохранении: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                throw; // Пробрасываем исключение дальше
            }
        }

        public bool RegisterUser(UserDTO userDto)
        {
            if (_unitOfWork.Users.GetByUsername(userDto.Username) != null)
                return false;

            // Парсим Role из string в int
            if (!int.TryParse(userDto.Role, out int roleInt))
            {
                // По умолчанию - фрилансер (0)
                roleInt = 0;
            }

            var user = new User
            {
                Username = userDto.Username,
                Password = userDto.Password,
                Email = userDto.Email,
                FullName = userDto.FullName,
                Role = roleInt, // int
                Rating = userDto.Rating, // decimal
                Description = userDto.Description,
                PortfolioLink = userDto.PortfolioLink,
                RegistrationDate = userDto.RegistrationDate ?? DateTime.Now,
                LastActivity = userDto.LastActivity ?? DateTime.Now,
                ResponsesCount = userDto.ResponsesCount,
                CompletedOrdersCount = userDto.CompletedOrdersCount
            };

            _unitOfWork.Users.Add(user);
            _unitOfWork.Save();
            return true;
        }

        public UserDTO GetUserByUsername(string username)
        {
            var user = _unitOfWork.Users.GetByUsername(username);
            if (user == null) return null;

            return MapToDTO(user);
        }

        public void UpdatePassword(int userId, string newPassword)
        {
            var user = _unitOfWork.Users.Get(userId);
            if (user == null) return;

            user.Password = newPassword;
            _unitOfWork.Users.Update(user);
            _unitOfWork.Save();
        }

        private UserDTO MapToDTO(User user)
        {
            return new UserDTO
            {
                Id = user.Id,
                Username = user.Username,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role.ToString(), // int -> string
                Rating = user.Rating, // decimal
                Description = user.Description,
                PortfolioLink = user.PortfolioLink,
                RegistrationDate = user.RegistrationDate,
                LastActivity = user.LastActivity,
                ResponsesCount = user.ResponsesCount,
                CompletedOrdersCount = user.CompletedOrdersCount,
                Balance = user.Balance // Добавьте эту строку
            };
        }
    }
}