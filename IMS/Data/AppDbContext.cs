using IMS.Models;
using Microsoft.EntityFrameworkCore;
namespace IMS.Data
{
    // Define your DbContext and entity classes below

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<UserModel> Users { get; set; }
        public DbSet<CategoryModel> Categories { get; set; }
        public DbSet<SupplierModel> Suppliers { get; set; }
        public DbSet<ProductModel> Products { get; set; }
        public DbSet<StockModel> Stocks { get; set; }
        public DbSet<StockMovementModel> StockMovements { get; set; }
        public DbSet<PurchaseOrderModel> PurchaseOrders { get; set; }
        public DbSet<PurchaseOrderItemModel> PurchaseOrderItems { get; set; }
        public DbSet<SalesOrderModel> SalesOrders { get; set; }
        public DbSet<SalesOrderItemModel> SalesOrderItems { get; set; }
        public DbSet<AuditLogModel> AuditLogs { get; set; }
    }
}
