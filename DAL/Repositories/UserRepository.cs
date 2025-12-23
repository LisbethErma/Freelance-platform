using FreelancePlatform.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FreelancePlatform.DAL.Repositories
{
   

    public class UserRepository : Repository<User>, IUserRepository
    {
        private readonly FreelancePlatformDbContext _context; // Используем конкретный контекст

        public UserRepository(FreelancePlatformDbContext context) : base(context)
        {
            _context = context;
        }

        public User GetByUsername(string username)
        {
            return _context.Users.FirstOrDefault(u => u.Username == username);
        }

        public User GetByEmail(string email)
        {
            return _context.Users.FirstOrDefault(u => u.Email == email);
        }

        public IEnumerable<User> GetAllFreelancers()
        {
            // Если Role - это int (например, 1 для Freelancer, 2 для Customer)
            return _context.Users.Where(u => u.Role == 1).ToList();
        }

        public IEnumerable<User> GetAllCustomers()
        {
            return _context.Users.Where(u => u.Role == 2).ToList();
        }

        public IEnumerable<Order> GetFreelancerOrders(int freelancerId)
        {
            return _context.Orders
                .Where(o => o.FreelancerId == freelancerId)
                .ToList();
        }

        public IEnumerable<User> GetFreelancers()
        {
            return GetAllFreelancers(); // Используем существующий метод
        }

        public IEnumerable<User> GetCustomers()
        {
            return GetAllCustomers(); // Используем существующий метод
        }

        public IEnumerable<User> GetFilteredFreelancers(decimal? minRating, string search)
        {
            var query = _context.Users.Where(u => u.Role == 1); // 1 = Freelancer

            if (minRating.HasValue)
            {
                query = query.Where(u => u.Rating >= minRating.Value);
            }

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(u =>
                    u.Username.Contains(search) ||
                    u.FullName.Contains(search) ||
                    u.Email.Contains(search));
            }

            return query.ToList();
        }
        public User Get(int id)
        {
            try
            {
                Console.WriteLine($"🔍 Поиск пользователя ID: {id} в БД...");
                var user = _context.Users.Find(id);

                if (user == null)
                {
                    Console.WriteLine($"❌ Пользователь ID: {id} не найден");
                }
                else
                {
                    Console.WriteLine($"✅ Пользователь найден: {user.Username}");
                    Console.WriteLine($"   Баланс: {user.Balance} коп.");
                }

                return user;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"💥 Ошибка при поиске пользователя: {ex.Message}");
                throw;
            }
        }
        // В UserRepository.cs
        public void Update(User entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            _context.Entry(entity).State = System.Data.Entity.EntityState.Modified;
        }


        public User Authenticate(string username, string password)
        {
            // Предполагается, что у User есть поле PasswordHash
            var user = GetByUsername(username);
            if (user == null)
                return null;

            // Здесь должна быть проверка пароля
            // Пример: if (!VerifyPasswordHash(password, user.PasswordHash)) return null;

            return user;
        }
    }
}