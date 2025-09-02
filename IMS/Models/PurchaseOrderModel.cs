using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IMS.Models
{

    [Table("purchase_orders")]
    public class PurchaseOrderModel
    {
        [Key]
        [Column("po_id")]
        public int PoId { get; set; }

        [Required]
        [Column("supplier_id")]
        public int SupplierId { get; set; }
        public SupplierModel Supplier { get; set; }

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

        public ICollection<PurchaseOrderItemModel>? PurchaseOrderItems { get; set; }
    }

    [Table("purchase_order_items")]
    public class PurchaseOrderItemModel
    {
        [Key]
        [Column("poi_id")]
        public int PoiId { get; set; }

        [Required]
        [Column("po_id")]
        public int PoId { get; set; }
        public PurchaseOrderModel PurchaseOrder { get; set; }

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
