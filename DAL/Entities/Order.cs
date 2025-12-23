using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FreelancePlatform.DAL.Entities
{
    [Table("orders", Schema = "public")]
    public class Order
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("title")]
        public string Title { get; set; }

        [Column("description")]
        public string Description { get; set; }

        [Column("budget")]
        public int Budget { get; set; } // в копейках

        [Column("deadline")]
        public DateTime? Deadline { get; set; }

        [Column("category")]
        public string Category { get; set; }

        [Column("status")]
        public int Status { get; set; } // 0 - открыт, 1 - в работе, 2 - завершен, 3 - отменен, 4 - оплачен

        [Column("customerid")]
        [ForeignKey("Customer")]
        public int CustomerId { get; set; }

        [Column("freelancerid")]
        [ForeignKey("Freelancer")]
        public int? FreelancerId { get; set; }

        [Column("createddate")]
        public DateTime? CreatedDate { get; set; }

        [Column("startdate")]
        public DateTime? StartDate { get; set; }

        [Column("completiondate")]
        public DateTime? CompletionDate { get; set; }

        [Column("customerrating")]
        public int? CustomerRating { get; set; }

        [Column("freelancerrating")]
        public int? FreelancerRating { get; set; }

        // Навигационные свойства
        public virtual User Customer { get; set; }
        public virtual User Freelancer { get; set; }

        // Вспомогательное свойство для отображения бюджета в рублях
        [NotMapped]
        public decimal BudgetDecimal => Budget / 100m;
    }
}