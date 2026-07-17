using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using WDMS.Application.Common;
using WDMS.Application.DTOs;
using WDMS.Application.Interfaces;
using WDMS.Domain.Entities;
using WDMS.Domain.Enums;

namespace WDMS.Application.Services;

public class ReportService : IReportService
{
    private readonly IUnitOfWork _uow;

    public ReportService(IUnitOfWork uow)
    {
        _uow = uow;
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public async Task<Result<ProfitLossReportDto>> GetProfitLossAsync(DateTime from, DateTime to, CancellationToken ct = default)
    {
        var range = DateRangeHelper.Normalize(from, to);
        var products = (await _uow.Products.GetAllAsync(ct)).ToDictionary(p => p.Id);

        var invoices = (await _uow.Invoices.GetAllAsync(ct))
            .Where(i => i.InvoiceDate >= range.FromInclusive && i.InvoiceDate < range.ToExclusive).ToList();
        var customerSales = invoices.Sum(i => i.Total);

        var invoiceItems = await _uow.InvoiceItems.GetAllAsync(ct);
        decimal invoiceCost = 0;
        foreach (var inv in invoices)
        {
            foreach (var item in invoiceItems.Where(ii => ii.InvoiceId == inv.Id))
            {
                if (products.TryGetValue(item.ProductId, out var p))
                    invoiceCost += item.Quantity * p.PurchasePrice;
            }
        }

        var returns = (await _uow.Returns.GetAllAsync(ct))
            .Where(r => r.ReturnDate >= range.FromInclusive && r.ReturnDate < range.ToExclusive).ToList();
        var repSales = returns.Sum(r => r.SoldValue);

        var returnItems = await _uow.ReturnItems.GetAllAsync(ct);
        decimal repCost = 0;
        foreach (var ret in returns)
        {
            foreach (var ri in returnItems.Where(x => x.ReturnId == ret.Id))
            {
                var soldQty = ri.DeliveredQuantity - ri.ReturnedQuantity;
                if (products.TryGetValue(ri.ProductId, out var p))
                    repCost += soldQty * p.PurchasePrice;
            }
        }

        var totalSales = customerSales + repSales;
        var totalCost = invoiceCost + repCost;
        var expenses = (await _uow.Expenses.GetAllAsync(ct))
            .Where(e => e.ExpenseDate >= range.FromInclusive && e.ExpenseDate < range.ToExclusive)
            .Sum(e => e.Amount);

        var gross = totalSales - totalCost;
        return Result<ProfitLossReportDto>.Ok(new ProfitLossReportDto
        {
            From = range.FromInclusive,
            To = to.Date,
            TotalSales = totalSales,
            TotalCost = totalCost,
            GrossProfit = gross,
            TotalExpenses = expenses,
            NetProfit = gross - expenses,
            CustomerSales = customerSales,
            RepSales = repSales
        });
    }

    public async Task<Result<IReadOnlyList<InventoryMovementReportDto>>> GetInventoryMovementsAsync(DateTime from, DateTime to, CancellationToken ct = default)
    {
        var range = DateRangeHelper.Normalize(from, to);
        var txs = (await _uow.InventoryTransactions.GetAllAsync(ct))
            .Where(t => t.TransactionDate >= range.FromInclusive && t.TransactionDate < range.ToExclusive);
        var products = (await _uow.Products.GetAllAsync(ct)).ToDictionary(p => p.Id, p => p.Name);

        var typeNames = new Dictionary<TransactionType, string>
        {
            [TransactionType.In] = "دخول",
            [TransactionType.Out] = "خروج",
            [TransactionType.Adjustment] = "تسوية"
        };

        var list = txs.OrderByDescending(t => t.TransactionDate).Select(t => new InventoryMovementReportDto
        {
            Date = t.TransactionDate,
            ProductName = products.GetValueOrDefault(t.ProductId, ""),
            Type = typeNames.GetValueOrDefault(t.Type, t.Type.ToString()),
            Quantity = t.Quantity,
            Before = t.QuantityBefore,
            After = t.QuantityAfter,
            Reference = t.Reference
        }).ToList();

        return Result<IReadOnlyList<InventoryMovementReportDto>>.Ok(list);
    }

    public async Task<Result<IReadOnlyList<SalesReportDto>>> GetSalesReportAsync(DateTime from, DateTime to, CancellationToken ct = default)
    {
        var range = DateRangeHelper.Normalize(from, to);
        var list = new List<SalesReportDto>();
        var invoices = await _uow.Invoices.GetAllAsync(ct);
        var customers = (await _uow.Customers.GetAllAsync(ct)).ToDictionary(c => c.Id, c => c.Name);

        foreach (var inv in invoices.Where(i => i.InvoiceDate >= range.FromInclusive && i.InvoiceDate < range.ToExclusive))
        {
            list.Add(new SalesReportDto
            {
                Date = inv.InvoiceDate,
                Source = "فاتورة عميل",
                CustomerOrRep = customers.GetValueOrDefault(inv.CustomerId, ""),
                Amount = inv.Total,
                Reference = inv.InvoiceNumber
            });
        }

        var returns = await _uow.Returns.GetAllAsync(ct);
        var deliveries = (await _uow.Deliveries.GetAllAsync(ct)).ToDictionary(d => d.Id);
        var reps = (await _uow.Representatives.GetAllAsync(ct)).ToDictionary(r => r.Id, r => r.Name);

        foreach (var ret in returns.Where(r => r.ReturnDate >= range.FromInclusive && r.ReturnDate < range.ToExclusive))
        {
            if (deliveries.TryGetValue(ret.DeliveryId, out var d))
            {
                list.Add(new SalesReportDto
                {
                    Date = ret.ReturnDate,
                    Source = "مبيعات مندوب",
                    CustomerOrRep = reps.GetValueOrDefault(d.RepresentativeId, ""),
                    Amount = ret.SoldValue,
                    Reference = d.DeliveryNumber
                });
                if (ret.CollectedAmount > 0)
                {
                    list.Add(new SalesReportDto
                    {
                        Date = ret.ReturnDate,
                        Source = "تحصيل مندوب",
                        CustomerOrRep = reps.GetValueOrDefault(d.RepresentativeId, ""),
                        Amount = ret.CollectedAmount,
                        Reference = d.DeliveryNumber
                    });
                }
            }
        }

        return Result<IReadOnlyList<SalesReportDto>>.Ok(list.OrderByDescending(l => l.Date).ToList());
    }

    public async Task<Result<ReportsChartDto>> GetChartsAsync(DateTime from, DateTime to, CancellationToken ct = default)
    {
        var sales = await GetSalesReportAsync(from, to, ct);
        if (!sales.Success) return Result<ReportsChartDto>.Fail(sales.Error!);

        var byDay = sales.Data!
            .GroupBy(s => s.Date.Date)
            .OrderBy(g => g.Key)
            .Select(g => new ChartPointDto { Label = g.Key.ToString("yyyy-MM-dd"), Value = g.Sum(x => x.Amount) })
            .ToList();

        var bySource = sales.Data!
            .GroupBy(s => s.Source)
            .Select(g => new ChartPointDto { Label = g.Key, Value = g.Sum(x => x.Amount) })
            .ToList();

        var pl = await GetProfitLossAsync(from, to, ct);
        var profitBreakdown = pl.Success
            ? new List<ChartPointDto>
            {
                new() { Label = "مبيعات عملاء", Value = pl.Data!.CustomerSales },
                new() { Label = "مبيعات مندوبين", Value = pl.Data.RepSales },
                new() { Label = "تكلفة", Value = pl.Data.TotalCost },
                new() { Label = "مصروفات", Value = pl.Data.TotalExpenses },
                new() { Label = "صافي الربح", Value = pl.Data.NetProfit },
            }
            : [];

        return Result<ReportsChartDto>.Ok(new ReportsChartDto
        {
            SalesByDay = byDay,
            SalesBySource = bySource,
            ProfitBreakdown = profitBreakdown
        });
    }

    public async Task<Result<IReadOnlyList<RepSettlementReportDto>>> GetRepresentativeSettlementsAsync(DateTime from, DateTime to, CancellationToken ct = default)
    {
        var range = DateRangeHelper.Normalize(from, to);
        var deliveries = (await _uow.Deliveries.GetAllAsync(ct))
            .Where(d => d.DeliveryDate >= range.FromInclusive && d.DeliveryDate < range.ToExclusive)
            .OrderByDescending(d => d.DeliveryDate)
            .ToList();

        var reps = (await _uow.Representatives.GetAllAsync(ct)).ToDictionary(r => r.Id, r => r.Name);
        var returns = (await _uow.Returns.GetAllAsync(ct)).ToDictionary(r => r.DeliveryId);
        var deliveryItems = await _uow.DeliveryItems.GetAllAsync(ct);
        var returnItems = await _uow.ReturnItems.GetAllAsync(ct);
        var products = (await _uow.Products.GetAllAsync(ct)).ToDictionary(p => p.Id, p => p.Name);

        var reports = new List<RepSettlementReportDto>();
        foreach (var d in deliveries)
        {
            returns.TryGetValue(d.Id, out var ret);
            var dItems = deliveryItems.Where(i => i.DeliveryId == d.Id).ToList();
            var lines = new List<RepSettlementLineDto>();

            foreach (var di in dItems)
            {
                var ri = ret != null
                    ? returnItems.FirstOrDefault(x => x.ReturnId == ret.Id && x.ProductId == di.ProductId)
                    : null;
                var returnedQty = ri?.ReturnedQuantity ?? 0;
                var soldQty = di.Quantity - returnedQty;
                lines.Add(new RepSettlementLineDto
                {
                    ProductName = products.GetValueOrDefault(di.ProductId, $"#{di.ProductId}"),
                    DeliveredQty = di.Quantity,
                    ReturnedQty = returnedQty,
                    SoldQty = soldQty,
                    UnitPrice = di.UnitPrice,
                    LineTotal = soldQty * di.UnitPrice
                });
            }

            reports.Add(new RepSettlementReportDto
            {
                DeliveryId = d.Id,
                DeliveryNumber = d.DeliveryNumber,
                RepresentativeName = reps.GetValueOrDefault(d.RepresentativeId, ""),
                DeliveryDate = d.DeliveryDate,
                SettlementDate = ret?.ReturnDate,
                Status = d.Status.ToString(),
                TotalDelivered = d.TotalValue,
                SoldValue = ret?.SoldValue ?? 0,
                ReturnedValue = ret?.ReturnedValue ?? 0,
                CollectedAmount = ret?.CollectedAmount ?? d.CollectedAmount,
                ShortageOrSurplus = ret?.ShortageOrSurplus ?? 0,
                RemainingOnRep = ret?.RemainingOnRepresentative ?? d.TotalValue,
                Lines = lines
            });
        }

        return Result<IReadOnlyList<RepSettlementReportDto>>.Ok(reports);
    }

    public async Task<Result> AddExpenseAsync(ExpenseCreateDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Description)) return Result.Fail("وصف المصروف مطلوب");
        if (dto.Amount <= 0) return Result.Fail("المبلغ يجب أن يكون أكبر من صفر");

        await _uow.Expenses.AddAsync(new Expense
        {
            Description = dto.Description,
            Amount = dto.Amount,
            ExpenseDate = dto.ExpenseDate ?? DateTime.Now,
            Category = dto.Category
        }, ct);
        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }

    public Task ExportToExcelAsync<T>(IReadOnlyList<T> data, string filePath, string sheetName, CancellationToken ct = default)
    {
        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add(sheetName);
        var props = typeof(T).GetProperties();
        for (int c = 0; c < props.Length; c++)
            ws.Cell(1, c + 1).Value = props[c].Name;

        for (int r = 0; r < data.Count; r++)
        {
            for (int c = 0; c < props.Length; c++)
            {
                var val = props[c].GetValue(data[r]);
                ws.Cell(r + 2, c + 1).Value = val?.ToString() ?? "";
            }
        }
        workbook.SaveAs(filePath);
        return Task.CompletedTask;
    }

    public Task ExportToPdfAsync(string title, IReadOnlyList<string[]> rows, string filePath, CancellationToken ct = default)
    {
        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.Header().Text(title).FontSize(18).Bold();
                page.Content().Table(table =>
                {
                    table.ColumnsDefinition(c =>
                    {
                        for (int i = 0; i < (rows.FirstOrDefault()?.Length ?? 1); i++)
                            c.RelativeColumn();
                    });
                    if (rows.Count > 0)
                    {
                        foreach (var cell in rows[0])
                            table.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text(cell).Bold();
                        foreach (var row in rows.Skip(1))
                            foreach (var cell in row)
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(cell);
                    }
                });
                page.Footer().AlignCenter().Text(t => { t.Span("صفحة "); t.CurrentPageNumber(); });
            });
        }).GeneratePdf(filePath);

        return Task.CompletedTask;
    }
}
