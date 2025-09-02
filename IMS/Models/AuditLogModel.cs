using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IMS.Models
{
    [Table("audit_logs")]
    public class AuditLogModel
    {
        [Key]
        [Column("log_id")]
        public int LogId { get; set; }

        [Column("user_id")]
        public int? UserId { get; set; }
        public UserModel User { get; set; }

        [Required, MaxLength(100)]
        [Column("action")]
        public string Action { get; set; }

        [Column("details")]
        public string Details { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

}
