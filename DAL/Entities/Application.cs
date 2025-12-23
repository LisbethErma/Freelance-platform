using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FreelancePlatform.DAL.Entities
{
    [Table("applications", Schema = "public")]
    public class Application
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("order_id")]
        public int OrderId { get; set; }

        [Required]
        [Column("freelancer_id")]
        public int FreelancerId { get; set; }

        [Column("customerid")]
        public int? CustomerId { get; set; } // Добавьте это поле

        [Column("cover_letter")]
        [MaxLength(2000)]
        public string CoverLetter { get; set; }

        [Column("proposed_budget")]
        public int? ProposedBudget { get; set; }

        [Required]
        [Column("status")]
        [MaxLength(50)]
        public string Status { get; set; } = "pending";

        [Required]
        [Column("applied_at")]
        public DateTime AppliedAt { get; set; } = DateTime.Now;

        [Column("type")]
        [MaxLength(50)]
        public string Type { get; set; } = "Regular"; // Добавьте это поле

        [Column("message")]
        [MaxLength(1000)]
        public string Message { get; set; } // Добавьте это поле

        // Навигационные свойства
        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }

        [ForeignKey("FreelancerId")]
        public virtual User Freelancer { get; set; }

        [ForeignKey("CustomerId")]
        public virtual User Customer { get; set; }

        // Вычисляемое свойство для удобства
        [NotMapped]
        public decimal? ProposedBudgetDecimal => ProposedBudget.HasValue ? ProposedBudget.Value / 100m : (decimal?)null;
    }
}