using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FreelancePlatform.DAL.Entities
{
    [Table("users", Schema = "public")]
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("username")]
        public string Username { get; set; }

        [Required]
        [Column("password")]
        public string Password { get; set; }

        // 0 — Freelancer, 1 — Customer
        [Column("role")]
        public int Role { get; set; }

        [Column("email")]
        public string Email { get; set; }

        [Column("fullname")]
        public string FullName { get; set; }

        [Column("rating")]
        public decimal Rating { get; set; }

        [Column("description")]
        public string Description { get; set; }

        [Column("portfoliolink")]
        public string PortfolioLink { get; set; }

        [Column("registrationdate")]
        public DateTime? RegistrationDate { get; set; }

        [Column("lastactivity")]
        public DateTime? LastActivity { get; set; }

        [Column("responsescount")]
        public int ResponsesCount { get; set; }

        [Column("completedorderscount")]
        public int CompletedOrdersCount { get; set; }

        [Column("balance")]
        public int Balance { get; set; } = 0; // Храним в копейках

        // Навигационные свойства для заказов
        [InverseProperty("Customer")]
        public virtual ICollection<Order> OrdersAsCustomer { get; set; }

        [InverseProperty("Freelancer")]
        public virtual ICollection<Order> OrdersAsFreelancer { get; set; }

        // ДОБАВЬТЕ эти свойства если они нужны:
        // public virtual ICollection<Application> Applications { get; set; }
    }
}