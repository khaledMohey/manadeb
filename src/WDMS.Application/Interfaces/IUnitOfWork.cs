using WDMS.Domain.Entities;

namespace WDMS.Application.Interfaces;

public interface IUnitOfWork : IDisposable, IAsyncDisposable
{
    IRepository<Product> Products { get; }
    IRepository<InventoryTransaction> InventoryTransactions { get; }
    IRepository<RawMaterial> RawMaterials { get; }
    IRepository<RawMaterialTransaction> RawMaterialTransactions { get; }
    IRepository<ProductBatch> ProductBatches { get; }
    IRepository<ProductBatchMaterial> ProductBatchMaterials { get; }
    IRepository<Representative> Representatives { get; }
    IRepository<RepresentativeDelivery> Deliveries { get; }
    IRepository<RepresentativeDeliveryItem> DeliveryItems { get; }
    IRepository<RepresentativeReturn> Returns { get; }
    IRepository<RepresentativeReturnItem> ReturnItems { get; }
    IRepository<Customer> Customers { get; }
    IRepository<CustomerPayment> CustomerPayments { get; }
    IRepository<Invoice> Invoices { get; }
    IRepository<InvoiceItem> InvoiceItems { get; }
    IRepository<Attendance> Attendances { get; }
    IRepository<Salary> Salaries { get; }
    IRepository<Expense> Expenses { get; }
    IRepository<Account> Accounts { get; }
    IRepository<AppUser> AppUsers { get; }
    IRepository<AppSession> AppSessions { get; }
    IRepository<RepresentativeStock> RepresentativeStocks { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
