using System.Collections.Generic;
using API_CONSUME.Models;
using Microsoft.EntityFrameworkCore;

namespace Inventory_Management.Models
{
    public partial class InventoryManagementContext : DbContext
    {
        public InventoryManagementContext(DbContextOptions<InventoryManagementContext> options)
            : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<SalesOrder> SalesOrders { get; set; }
        public DbSet<StockTransaction> StockTransactions { get; set; }
    }
}
