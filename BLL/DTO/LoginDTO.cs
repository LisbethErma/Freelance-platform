namespace FreelancePlatform.BLL.DTO
{
    public class LoginDTO
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public int Role { get; set; } // 0 - Freelancer, 1 - Customer, 2 - Admin
    }
}