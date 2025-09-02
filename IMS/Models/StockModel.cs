using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IMS.Models
{
    [Table("stocks")]
    public class StockModel
    {
        [Key]
        [Column("stock_id")]
        public int StockId { get; set; }

        [Required]
        [Column("product_id")]
        public int ProductId { get; set; }
        public ProductModel Product { get; set; }

        [Column("current_qty")]
        public int CurrentQty { get; set; } = 0;

        [Column("last_updated")]
        public DateTime LastUpdated { get; set; } = DateTime.Now;
    }

    [Table("stock_movements")]
    public class StockMovementModel
    {
        [Key]
        [Column("movement_id")]
        public int MovementId { get; set; }

        [Required]
        [Column("product_id")]
        public int ProductId { get; set; }
        public ProductModel Product { get; set; }

        [Required]
        [Column("user_id")]
        public int UserId { get; set; }
        public UserModel User { get; set; }

        [Required, MaxLength(20)]
        [Column("movement_type")]
        public string MovementType { get; set; }

        [Required]
        [Column("quantity")]
        public int Quantity { get; set; }

        [Column("reason")]
        public string Reason { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

}
