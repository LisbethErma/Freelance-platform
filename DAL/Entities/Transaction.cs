using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FreelancePlatform.DAL.Entities
{
    [Table("transactions", Schema = "public")]
    public class Transaction
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("user_id")]
        public int UserId { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("type")]
        public string Type { get; set; } // "Вывод средств", "Пополнение", "Оплата заказа"

        [Required]
        [Column("amount")]
        public int Amount { get; set; } // в копейках

        [Column("description")]
        public string Description { get; set; }

        [Required]
        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("order_id")]
        public int? OrderId { get; set; } // Если связано с заказом

        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}
