using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IMS.Models
{
    [Table("sales_orders")]
    public class SalesOrderModel
    {
        [Key]
        [Column("so_id")]
        public int SoId { get; set; }

        [MaxLength(255)]
        [Column("customer_name")]
        public string? CustomerName { get; set; }

        [Required]
        [Column("user_id")]
        public int UserId { get; set; }
        public UserModel User { get; set; }

        [Required, MaxLength(20)]
        [Column("status")]
        public string Status { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public ICollection<SalesOrderItemModel>? SalesOrderItems { get; set; }
    }

    [Table("sales_order_items")]
    public class SalesOrderItemModel
    {
        [Key]
        [Column("soi_id")]
        public int SoiId { get; set; }

        [Required]
        [Column("so_id")]
        public int SoId { get; set; }
        public SalesOrderModel SalesOrder { get; set; }

        [Required]
        [Column("product_id")]
        public int ProductId { get; set; }
        public ProductModel Product { get; set; }

        [Required]
        [Column("quantity")]
        public int Quantity { get; set; }

        [Column("price", TypeName = "decimal(12,2)")]
        public decimal Price { get; set; }
    }


}
