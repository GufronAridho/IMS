using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IMS.Models
{
    [Table("users")]
    public class UserModel
    {
        [Key]
        [Column("user_id")]
        public int UserId { get; set; }

        [Required, MaxLength(255)]
        [Column("username")]
        public string Username { get; set; }

        [Required, MaxLength(255)]
        [Column("email")]
        public string Email { get; set; }

        [Required]
        [Column("password_hash")]
        public string PasswordHash { get; set; }

        [Required, MaxLength(20)]
        [Column("role")]
        public string Role { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public ICollection<StockMovementModel>? StockMovements { get; set; }
        public ICollection<PurchaseOrderModel>? PurchaseOrders { get; set; }
        public ICollection<SalesOrderModel>? SalesOrders { get; set; }
        public ICollection<AuditLogModel>? AuditLogs { get; set; }
    }

    public class LoginInput
    {
        [Required, MaxLength(255)]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }

        //[Required, MaxLength(255)]
        //public string Email { get; set; }

        //[Required, MaxLength(20)]
        //public string Role { get; set; }
    }

    public class LoginRegister
    {
        [Required, MaxLength(255)]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }

        [Required, MaxLength(255)]
        public string Email { get; set; }

        [Required, MaxLength(20)]
        public string Role { get; set; }
    }

}
