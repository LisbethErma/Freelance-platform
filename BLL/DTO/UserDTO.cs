using System;

namespace FreelancePlatform.BLL.DTO
{
    public class UserDTO
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } // 0 — Freelancer, 1 — Customer
        public string Email { get; set; }
        public string FullName { get; set; }
        public decimal Rating { get; set; }
        public string Description { get; set; }
        public string PortfolioLink { get; set; }
        public DateTime? RegistrationDate { get; set; }
        public DateTime? LastActivity { get; set; }
        public int ResponsesCount { get; set; }
        public int CompletedOrdersCount { get; set; }
        public int Balance { get; set; } // Добавьте это свойство
    }
}