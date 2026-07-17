using Microsoft.EntityFrameworkCore;
using WDMS.Domain.Entities;

namespace WDMS.Infrastructure.Data;

public class WdmsDbContext : DbContext
{
    public WdmsDbContext(DbContextOptions<WdmsDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<InventoryTransaction> InventoryTransactions => Set<InventoryTransaction>();
    public DbSet<RawMaterial> RawMaterials => Set<RawMaterial>();
    public DbSet<RawMaterialTransaction> RawMaterialTransactions => Set<RawMaterialTransaction>();
    public DbSet<ProductBatch> ProductBatches => Set<ProductBatch>();
    public DbSet<ProductBatchMaterial> ProductBatchMaterials => Set<ProductBatchMaterial>();
    public DbSet<Representative> Representatives => Set<Representative>();
    public DbSet<RepresentativeDelivery> RepresentativeDeliveries => Set<RepresentativeDelivery>();
    public DbSet<RepresentativeDeliveryItem> RepresentativeDeliveryItems => Set<RepresentativeDeliveryItem>();
    public DbSet<RepresentativeReturn> RepresentativeReturns => Set<RepresentativeReturn>();
    public DbSet<RepresentativeReturnItem> RepresentativeReturnItems => Set<RepresentativeReturnItem>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<CustomerPayment> CustomerPayments => Set<CustomerPayment>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceItem> InvoiceItems => Set<InvoiceItem>();
    public DbSet<Attendance> Attendances => Set<Attendance>();
    public DbSet<Salary> Salaries => Set<Salary>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<AppUser> AppUsers => Set<AppUser>();
    public DbSet<AppSession> AppSessions => Set<AppSession>();
    public DbSet<RepresentativeStock> RepresentativeStocks => Set<RepresentativeStock>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>(e =>
        {
            e.HasIndex(x => x.Code).IsUnique();
            e.Property(x => x.SalePrice).HasPrecision(18, 2);
            e.Property(x => x.PurchasePrice).HasPrecision(18, 2);
            e.Property(x => x.CurrentQuantity).HasPrecision(18, 3);
            e.Property(x => x.MinimumStock).HasPrecision(18, 3);
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<InventoryTransaction>(e =>
        {
            e.Property(x => x.Quantity).HasPrecision(18, 3);
            e.HasOne(x => x.Product).WithMany(p => p.InventoryTransactions).HasForeignKey(x => x.ProductId);
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<RawMaterial>(e =>
        {
            e.HasIndex(x => x.Code).IsUnique();
            e.Property(x => x.CurrentQuantity).HasPrecision(18, 3);
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<RawMaterialTransaction>(e =>
        {
            e.Property(x => x.Quantity).HasPrecision(18, 3);
            e.Property(x => x.QuantityBefore).HasPrecision(18, 3);
            e.Property(x => x.QuantityAfter).HasPrecision(18, 3);
            e.HasOne(x => x.RawMaterial).WithMany(r => r.Transactions).HasForeignKey(x => x.RawMaterialId);
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<ProductBatch>(e =>
        {
            e.HasIndex(x => x.BatchNumber).IsUnique();
            e.Property(x => x.Quantity).HasPrecision(18, 3);
            e.Property(x => x.RemainingQuantity).HasPrecision(18, 3);
            e.Property(x => x.UnitCost).HasPrecision(18, 2);
            e.Property(x => x.SalePrice).HasPrecision(18, 2);
            e.HasOne(x => x.Product).WithMany(p => p.Batches).HasForeignKey(x => x.ProductId);
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<ProductBatchMaterial>(e =>
        {
            e.Property(x => x.Quantity).HasPrecision(18, 3);
            e.HasOne(x => x.ProductBatch).WithMany(b => b.Materials).HasForeignKey(x => x.ProductBatchId);
            e.HasOne(x => x.RawMaterial).WithMany(r => r.BatchMaterials).HasForeignKey(x => x.RawMaterialId);
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<Representative>(e => e.HasQueryFilter(x => !x.IsDeleted));

        modelBuilder.Entity<RepresentativeDelivery>(e =>
        {
            e.HasIndex(x => x.DeliveryNumber).IsUnique();
            e.HasOne(x => x.Representative).WithMany(r => r.Deliveries).HasForeignKey(x => x.RepresentativeId);
            e.Property(x => x.TotalValue).HasPrecision(18, 2);
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<RepresentativeDeliveryItem>(e =>
        {
            e.HasOne(x => x.Delivery).WithMany(d => d.Items).HasForeignKey(x => x.DeliveryId);
            e.HasOne(x => x.Product).WithMany(p => p.DeliveryItems).HasForeignKey(x => x.ProductId);
            e.Property(x => x.Quantity).HasPrecision(18, 3);
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<RepresentativeReturn>(e =>
        {
            e.HasOne(x => x.Delivery).WithOne(d => d.Return).HasForeignKey<RepresentativeReturn>(x => x.DeliveryId);
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<RepresentativeReturnItem>(e =>
        {
            e.HasOne(x => x.Return).WithMany(r => r.Items).HasForeignKey(x => x.ReturnId);
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<Customer>(e =>
        {
            e.Property(x => x.Balance).HasPrecision(18, 2);
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<CustomerPayment>(e =>
        {
            e.Property(x => x.Amount).HasPrecision(18, 2);
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<Invoice>(e =>
        {
            e.HasIndex(x => x.InvoiceNumber).IsUnique();
            e.HasOne(x => x.Customer).WithMany(c => c.Invoices).HasForeignKey(x => x.CustomerId);
            e.HasOne(x => x.Representative).WithMany(r => r.Invoices).HasForeignKey(x => x.RepresentativeId);
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<InvoiceItem>(e =>
        {
            e.HasOne(x => x.Invoice).WithMany(i => i.Items).HasForeignKey(x => x.InvoiceId);
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<RepresentativeStock>(e =>
        {
            e.Property(x => x.Quantity).HasPrecision(18, 3);
            e.Property(x => x.UnitCost).HasPrecision(18, 2);
            e.Property(x => x.SalePrice).HasPrecision(18, 2);
            e.HasOne(x => x.Representative).WithMany(r => r.Stocks).HasForeignKey(x => x.RepresentativeId);
            e.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId);
            e.HasOne(x => x.ProductBatch).WithMany().HasForeignKey(x => x.ProductBatchId);
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<AppUser>(e =>
        {
            e.HasIndex(x => x.Username).IsUnique();
            e.HasOne(x => x.Representative).WithMany().HasForeignKey(x => x.RepresentativeId);
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<AppSession>(e =>
        {
            e.HasIndex(x => x.Token).IsUnique();
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<Attendance>(e =>
        {
            e.HasOne(x => x.Representative).WithMany(r => r.Attendances).HasForeignKey(x => x.RepresentativeId);
            e.Property(x => x.WorkHours).HasPrecision(18, 2);
            e.Property(x => x.HourlyRate).HasPrecision(18, 2);
            e.HasIndex(x => new { x.RepresentativeId, x.WorkDate });
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<Salary>(e => e.HasQueryFilter(x => !x.IsDeleted));
        modelBuilder.Entity<Expense>(e => e.HasQueryFilter(x => !x.IsDeleted));
        modelBuilder.Entity<Account>(e => e.HasQueryFilter(x => !x.IsDeleted));

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>().HasData(
            new Account { Id = 1, Name = "الصندوق", Code = "1001", Type = "Asset", Balance = 0, CreatedAt = DateTime.UtcNow },
            new Account { Id = 2, Name = "المبيعات", Code = "4001", Type = "Revenue", Balance = 0, CreatedAt = DateTime.UtcNow },
            new Account { Id = 3, Name = "المشتريات", Code = "5001", Type = "Expense", Balance = 0, CreatedAt = DateTime.UtcNow }
        );
    }
}
