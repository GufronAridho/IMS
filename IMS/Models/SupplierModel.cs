using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IMS.Models
{

    [Table("suppliers")]
    public class SupplierModel
    {
        [Key]
        [Column("supplier_id")]
        public int SupplierId { get; set; }

        [Required, MaxLength(255)]
        [Column("supplier_name")]
        public string SupplierName { get; set; }

        [MaxLength(100)]
        [Column("contact_name")]
        public string? ContactName { get; set; }

        [MaxLength(50)]
        [Column("phone")]
        public string? Phone { get; set; }

        [MaxLength(255)]
        [Column("email")]
        public string? Email { get; set; }

        [Column("address")]
        public string? Address { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public ICollection<ProductModel>? Products { get; set; }
        public ICollection<PurchaseOrderModel>? PurchaseOrders { get; set; }
    }

}
