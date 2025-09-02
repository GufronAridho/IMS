using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IMS.Models
{
    [Table("products")]
    public class ProductModel
    {
        [Key]
        [Column("product_id")]
        public int ProductId { get; set; }

        [Required, MaxLength(50)]
        [Column("sku")]
        public string SKU { get; set; }

        [Required, MaxLength(255)]
        [Column("product_name")]
        public string ProductName { get; set; }

        [Column("category_id")]
        public int? CategoryId { get; set; }
        public CategoryModel Category { get; set; }

        [Column("supplier_id")]
        public int? SupplierId { get; set; }
        public SupplierModel Supplier { get; set; }

        [Required, MaxLength(50)]
        [Column("unit")]
        public string Unit { get; set; }

        [Column("price", TypeName = "decimal(12,2)")]
        public decimal Price { get; set; } = 0;

        [Column("reorder_level")]
        public int ReorderLevel { get; set; } = 0;

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public StockModel Stock { get; set; }
        public ICollection<StockMovementModel>? StockMovements { get; set; }
        public ICollection<PurchaseOrderItemModel>? PurchaseOrderItems { get; set; }
        public ICollection<SalesOrderItemModel>? SalesOrderItems { get; set; }
    }

}
