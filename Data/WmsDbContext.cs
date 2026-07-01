using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.Data;

public class WmsDbContext : DbContext
{
    public WmsDbContext(DbContextOptions<WmsDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<GoodsReceipt> GoodsReceipts => Set<GoodsReceipt>();
    public DbSet<GoodsReceiptDetail> GoodsReceiptDetails => Set<GoodsReceiptDetail>();
    public DbSet<GoodsIssue> GoodsIssues => Set<GoodsIssue>();
    public DbSet<GoodsIssueDetail> GoodsIssueDetails => Set<GoodsIssueDetail>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<PurchaseOrderDetail> PurchaseOrderDetails => Set<PurchaseOrderDetail>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>().HasKey(x => x.UserId);
        modelBuilder.Entity<Item>().HasKey(x => x.ItemId);
        modelBuilder.Entity<Category>().HasKey(x => x.CategoryId);
        modelBuilder.Entity<Category>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<Supplier>().HasKey(x => x.SupplierId);
        modelBuilder.Entity<GoodsReceipt>().HasKey(x => x.ReceiptId);
        modelBuilder.Entity<GoodsReceiptDetail>().HasKey(x => x.ReceiptDetailId);
        modelBuilder.Entity<GoodsIssue>().HasKey(x => x.IssueId);
        modelBuilder.Entity<GoodsIssueDetail>().HasKey(x => x.IssueDetailId);
        modelBuilder.Entity<StockMovement>().HasKey(x => x.MovementId);
        modelBuilder.Entity<PurchaseOrder>().HasKey(x => x.PurchaseOrderId);
        modelBuilder.Entity<PurchaseOrderDetail>().HasKey(x => x.PurchaseOrderDetailId);

        modelBuilder.Entity<User>().HasIndex(x => x.Email).IsUnique();
        modelBuilder.Entity<Item>().HasIndex(x => x.ItemCode).IsUnique();
        modelBuilder.Entity<Item>().Property(x => x.CategoryId).IsRequired();

        modelBuilder.Entity<Item>().Property(x => x.CurrentStock).HasPrecision(18, 2);
        modelBuilder.Entity<Item>().Property(x => x.MinimumStock).HasPrecision(18, 2);
        modelBuilder.Entity<GoodsReceiptDetail>().Property(x => x.Quantity).HasPrecision(18, 2);
        modelBuilder.Entity<GoodsIssueDetail>().Property(x => x.Quantity).HasPrecision(18, 2);
        modelBuilder.Entity<StockMovement>().Property(x => x.Quantity).HasPrecision(18, 2);
        modelBuilder.Entity<StockMovement>().Property(x => x.BalanceAfterTransaction).HasPrecision(18, 2);

        modelBuilder.Entity<Item>()
            .HasOne(x => x.Category)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GoodsReceipt>()
            .HasOne(x => x.Supplier)
            .WithMany(x => x.GoodsReceipts)
            .HasForeignKey(x => x.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GoodsReceipt>()
            .HasOne(x => x.User)
            .WithMany(x => x.GoodsReceipts)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GoodsIssue>()
            .HasOne(x => x.User)
            .WithMany(x => x.GoodsIssues)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PurchaseOrder>()
            .HasOne(x => x.Supplier)
            .WithMany(x => x.PurchaseOrders)
            .HasForeignKey(x => x.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PurchaseOrder>()
            .HasOne(x => x.User)
            .WithMany(x => x.PurchaseOrders)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PurchaseOrderDetail>()
            .HasOne(x => x.PurchaseOrder)
            .WithMany(x => x.Details)
            .HasForeignKey(x => x.PurchaseOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PurchaseOrderDetail>()
            .HasOne(x => x.Item)
            .WithMany()
            .HasForeignKey(x => x.ItemId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PurchaseOrderDetail>().Property(x => x.Quantity).HasPrecision(18, 2);
        modelBuilder.Entity<PurchaseOrderDetail>().Property(x => x.ReceivedQuantity).HasPrecision(18, 2);
    }
}
