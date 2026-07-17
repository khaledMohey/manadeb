using WDMS.Application.Common;
using WDMS.Application.DTOs;
using WDMS.Application.Interfaces;
using WDMS.Domain.Enums;

namespace WDMS.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IUnitOfWork _uow;
    private readonly IProductService _productService;

    public DashboardService(IUnitOfWork uow, IProductService productService)
    {
        _uow = uow;
        _productService = productService;
    }

    public async Task<Result<DashboardDto>> GetDashboardAsync(CancellationToken ct = default)
    {
        var (todayStart, todayEnd) = (DateTime.Today, DateTime.Today.AddDays(1));
        var products = (await _uow.Products.GetAllAsync(ct)).ToDictionary(p => p.Id);

        var invoices = (await _uow.Invoices.GetAllAsync(ct))
            .Where(i => i.InvoiceDate >= todayStart && i.InvoiceDate < todayEnd).ToList();
        var customerSalesToday = invoices.Sum(i => i.Total);

        var invoiceItems = await _uow.InvoiceItems.GetAllAsync(ct);
        var todayInvoiceIds = invoices.Select(i => i.Id).ToHashSet();
        var invoiceProfit = invoiceItems
            .Where(ii => todayInvoiceIds.Contains(ii.InvoiceId))
            .Sum(ii =>
            {
                var cost = products.GetValueOrDefault(ii.ProductId)?.PurchasePrice ?? 0;
                return (ii.UnitPrice - cost) * ii.Quantity;
            });

        var returns = (await _uow.Returns.GetAllAsync(ct))
            .Where(r => r.ReturnDate >= todayStart && r.ReturnDate < todayEnd).ToList();
        var repSalesToday = returns.Sum(r => r.SoldValue);

        var returnItems = await _uow.ReturnItems.GetAllAsync(ct);
        var todayReturnIds = returns.Select(r => r.Id).ToHashSet();
        var repProfit = returnItems
            .Where(ri => todayReturnIds.Contains(ri.ReturnId))
            .Sum(ri =>
            {
                var soldQty = ri.DeliveredQuantity - ri.ReturnedQuantity;
                var cost = products.GetValueOrDefault(ri.ProductId)?.PurchasePrice ?? 0;
                return (ri.UnitPrice - cost) * soldQty;
            });

        var deliveries = await _uow.Deliveries.GetAllAsync(ct);
        var collectionsToday = deliveries
            .Where(d => d.DeliveryDate >= todayStart && d.DeliveryDate < todayEnd)
            .Sum(d => d.CollectedAmount);

        // Also count collections recorded on settlement day
        collectionsToday += returns.Sum(r => r.CollectedAmount);

        var profitToday = invoiceProfit + repProfit;

        var lowStock = await _productService.GetLowStockAsync(ct);
        var reps = await _uow.Representatives.GetAllAsync(ct);
        var customers = await _uow.Customers.GetAllAsync(ct);

        return Result<DashboardDto>.Ok(new DashboardDto
        {
            TotalSalesToday = customerSalesToday + repSalesToday,
            TotalCollectionsToday = collectionsToday,
            TotalProfitToday = profitToday,
            ActiveRepresentatives = reps.Count(r => r.IsActive),
            LowStockProductsCount = lowStock.Data?.Count ?? 0,
            LowStockProducts = lowStock.Data?.Take(10).ToList() ?? [],
            OpenDeliveriesCount = deliveries.Count(d => d.Status == DeliveryStatus.Open),
            TotalCustomerDebt = customers.Where(c => c.Balance > 0).Sum(c => c.Balance)
        });
    }
}
