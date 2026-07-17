using WDMS.Application.Interfaces;
using WDMS.Domain.Entities;
using WDMS.Infrastructure.Data;

namespace WDMS.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly WdmsDbContext _context;

    public UnitOfWork(WdmsDbContext context)
    {
        _context = context;
        Products = new Repository<Product>(context);
        InventoryTransactions = new Repository<InventoryTransaction>(context);
        RawMaterials = new Repository<RawMaterial>(context);
        RawMaterialTransactions = new Repository<RawMaterialTransaction>(context);
        ProductBatches = new Repository<ProductBatch>(context);
        ProductBatchMaterials = new Repository<ProductBatchMaterial>(context);
        Representatives = new Repository<Representative>(context);
        Deliveries = new Repository<RepresentativeDelivery>(context);
        DeliveryItems = new Repository<RepresentativeDeliveryItem>(context);
        Returns = new Repository<RepresentativeReturn>(context);
        ReturnItems = new Repository<RepresentativeReturnItem>(context);
        Customers = new Repository<Customer>(context);
        CustomerPayments = new Repository<CustomerPayment>(context);
        Invoices = new Repository<Invoice>(context);
        InvoiceItems = new Repository<InvoiceItem>(context);
        Attendances = new Repository<Attendance>(context);
        Salaries = new Repository<Salary>(context);
        Expenses = new Repository<Expense>(context);
        Accounts = new Repository<Account>(context);
        AppUsers = new Repository<AppUser>(context);
        AppSessions = new Repository<AppSession>(context);
        RepresentativeStocks = new Repository<RepresentativeStock>(context);
    }

    public IRepository<Product> Products { get; }
    public IRepository<InventoryTransaction> InventoryTransactions { get; }
    public IRepository<RawMaterial> RawMaterials { get; }
    public IRepository<RawMaterialTransaction> RawMaterialTransactions { get; }
    public IRepository<ProductBatch> ProductBatches { get; }
    public IRepository<ProductBatchMaterial> ProductBatchMaterials { get; }
    public IRepository<Representative> Representatives { get; }
    public IRepository<RepresentativeDelivery> Deliveries { get; }
    public IRepository<RepresentativeDeliveryItem> DeliveryItems { get; }
    public IRepository<RepresentativeReturn> Returns { get; }
    public IRepository<RepresentativeReturnItem> ReturnItems { get; }
    public IRepository<Customer> Customers { get; }
    public IRepository<CustomerPayment> CustomerPayments { get; }
    public IRepository<Invoice> Invoices { get; }
    public IRepository<InvoiceItem> InvoiceItems { get; }
    public IRepository<Attendance> Attendances { get; }
    public IRepository<Salary> Salaries { get; }
    public IRepository<Expense> Expenses { get; }
    public IRepository<Account> Accounts { get; }
    public IRepository<AppUser> AppUsers { get; }
    public IRepository<AppSession> AppSessions { get; }
    public IRepository<RepresentativeStock> RepresentativeStocks { get; }

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await _context.SaveChangesAsync(ct);

    public void Dispose() => _context.Dispose();
    public async ValueTask DisposeAsync() => await _context.DisposeAsync();
}
