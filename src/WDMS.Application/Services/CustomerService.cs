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

public class CustomerService : ICustomerService
{
    private readonly IUnitOfWork _uow;

    public CustomerService(IUnitOfWork uow)
    {
        _uow = uow;
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public async Task<Result<IReadOnlyList<CustomerDto>>> GetAllAsync(string? search = null, CancellationToken ct = default)
    {
        var list = await _uow.Customers.GetAllAsync(ct);
        if (!string.IsNullOrWhiteSpace(search))
            list = list.Where(c => c.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
                || (c.Phone?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false)).ToList();
        return Result<IReadOnlyList<CustomerDto>>.Ok(list.Select(Map).OrderBy(c => c.Name).ToList());
    }

    public async Task<Result<CustomerDto>> CreateAsync(CustomerDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Name)) return Result<CustomerDto>.Fail("اسم التاجر مطلوب");
        var entity = new Customer
        {
            Name = dto.Name.Trim(),
            Phone = dto.Phone,
            Address = dto.Address,
            CreditLimit = dto.CreditLimit,
            Balance = dto.Balance,
            IsActive = dto.IsActive,
            Notes = dto.Notes
        };
        await _uow.Customers.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return Result<CustomerDto>.Ok(Map(entity));
    }

    public async Task<Result<CustomerDto>> UpdateAsync(int id, CustomerDto dto, CancellationToken ct = default)
    {
        var entity = await _uow.Customers.GetByIdAsync(id, ct);
        if (entity == null) return Result<CustomerDto>.Fail("التاجر غير موجود");
        entity.Name = dto.Name;
        entity.Phone = dto.Phone;
        entity.Address = dto.Address;
        entity.CreditLimit = dto.CreditLimit;
        entity.IsActive = dto.IsActive;
        entity.Notes = dto.Notes;
        await _uow.Customers.UpdateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return Result<CustomerDto>.Ok(Map(entity));
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        await _uow.Customers.DeleteAsync(id, ct);
        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }

    public async Task<Result> AddPaymentAsync(PaymentCreateDto dto, CancellationToken ct = default)
    {
        if (dto.Amount <= 0) return Result.Fail("المبلغ يجب أن يكون أكبر من صفر");
        var customer = await _uow.Customers.GetByIdAsync(dto.CustomerId, ct);
        if (customer == null) return Result.Fail("التاجر غير موجود");

        await _uow.CustomerPayments.AddAsync(new CustomerPayment
        {
            CustomerId = dto.CustomerId,
            Amount = dto.Amount,
            Method = dto.Method,
            IsDirectToWarehouse = dto.IsDirectToWarehouse,
            Reference = dto.Reference,
            Notes = dto.Notes,
            PaymentDate = DateTime.Now
        }, ct);

        customer.Balance -= dto.Amount;
        await _uow.Customers.UpdateAsync(customer, ct);
        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }

    public async Task<Result<int>> CreateInvoiceAsync(InvoiceCreateDto dto, CancellationToken ct = default)
    {
        if (dto.Items.Count == 0) return Result<int>.Fail("يجب إضافة منتجات للفاتورة");
        var customer = await _uow.Customers.GetByIdAsync(dto.CustomerId, ct);
        if (customer == null) return Result<int>.Fail("التاجر غير موجود");

        if (dto.RepresentativeId.HasValue)
        {
            var rep = await _uow.Representatives.GetByIdAsync(dto.RepresentativeId.Value, ct);
            if (rep == null) return Result<int>.Fail("المندوب غير موجود");
        }

        if (dto.PaymentMethod == PaymentMethod.Credit && dto.PaidAmount > 0 && dto.PaidAmount < 0)
            return Result<int>.Fail("مبلغ الدفع غير صالح");

        decimal subTotal = 0;
        var invoiceLines = new List<(int ProductId, decimal Quantity, decimal UnitPrice)>();

        foreach (var line in dto.Items)
        {
            if (line.Quantity <= 0) return Result<int>.Fail("الكمية يجب أن تكون أكبر من صفر");
            var product = await _uow.Products.GetByIdAsync(line.ProductId, ct);
            if (product == null) return Result<int>.Fail($"المنتج {line.ProductId} غير موجود");

            if (dto.RepresentativeId.HasValue)
            {
                if (line.RepresentativeStockId.HasValue)
                {
                    var lot = await _uow.RepresentativeStocks.GetByIdAsync(line.RepresentativeStockId.Value, ct);
                    if (lot == null || lot.RepresentativeId != dto.RepresentativeId.Value || lot.ProductId != line.ProductId)
                        return Result<int>.Fail($"دفعة المخزون غير موجودة للمنتج {product.Name}");
                    if (lot.Quantity < line.Quantity)
                        return Result<int>.Fail($"كمية غير كافية في الدفعة مع المندوب: {product.Name} (متاح: {lot.Quantity})");

                    lot.Quantity -= line.Quantity;
                    await _uow.RepresentativeStocks.UpdateAsync(lot, ct);
                    var price = lot.SalePrice > 0 ? lot.SalePrice : (line.UnitPrice > 0 ? line.UnitPrice : product.SalePrice);
                    invoiceLines.Add((line.ProductId, line.Quantity, price));
                    subTotal += line.Quantity * price;
                }
                else
                {
                    var lots = (await _uow.RepresentativeStocks.ListTrackedAsync(
                            s => s.RepresentativeId == dto.RepresentativeId.Value
                                 && s.ProductId == line.ProductId
                                 && s.Quantity > 0, ct))
                        .OrderBy(s => s.Id)
                        .ToList();

                    var available = lots.Sum(l => l.Quantity);
                    if (available < line.Quantity)
                        return Result<int>.Fail($"كمية غير كافية مع المندوب: {product.Name} (متاح: {available})");

                    var qtyLeft = line.Quantity;
                    foreach (var lot in lots)
                    {
                        if (qtyLeft <= 0) break;
                        var take = Math.Min(lot.Quantity, qtyLeft);
                        lot.Quantity -= take;
                        qtyLeft -= take;
                        await _uow.RepresentativeStocks.UpdateAsync(lot, ct);
                        var price = lot.SalePrice > 0 ? lot.SalePrice : (line.UnitPrice > 0 ? line.UnitPrice : product.SalePrice);
                        invoiceLines.Add((line.ProductId, take, price));
                        subTotal += take * price;
                    }
                }
            }
            else
            {
                if (product.CurrentQuantity < line.Quantity)
                    return Result<int>.Fail($"كمية غير كافية في المخزن: {product.Name}");
                product.CurrentQuantity -= line.Quantity;
                await _uow.Products.UpdateAsync(product, ct);
                var price = line.UnitPrice > 0 ? line.UnitPrice : product.SalePrice;
                invoiceLines.Add((line.ProductId, line.Quantity, price));
                subTotal += line.Quantity * price;
            }
        }

        var total = Math.Max(0, subTotal - dto.Discount);
        var paid = Math.Clamp(dto.PaidAmount, 0, total);

        // آجل: المدفوع صفر، جزئي: مدفوع أقل من الإجمالي
        if (dto.PaymentMethod == PaymentMethod.Credit)
            paid = Math.Min(paid, total);

        var invoice = new Invoice
        {
            InvoiceNumber = $"INV-{DateTime.Now:yyyyMMddHHmmss}",
            CustomerId = dto.CustomerId,
            RepresentativeId = dto.RepresentativeId,
            SubTotal = subTotal,
            Discount = dto.Discount,
            Total = total,
            PaidAmount = paid,
            PaymentMethod = dto.PaymentMethod,
            Status = paid >= total ? InvoiceStatus.Paid : paid > 0 ? InvoiceStatus.Partial : InvoiceStatus.Unpaid,
            Notes = dto.Notes,
            InvoiceDate = DateTime.Now
        };
        await _uow.Invoices.AddAsync(invoice, ct);
        await _uow.SaveChangesAsync(ct);

        foreach (var line in invoiceLines)
        {
            await _uow.InvoiceItems.AddAsync(new InvoiceItem
            {
                InvoiceId = invoice.Id,
                ProductId = line.ProductId,
                Quantity = line.Quantity,
                UnitPrice = line.UnitPrice
            }, ct);
        }

        var remaining = total - paid;
        if (remaining > 0)
            customer.Balance += remaining;

        await _uow.Customers.UpdateAsync(customer, ct);
        await _uow.SaveChangesAsync(ct);
        return Result<int>.Ok(invoice.Id);
    }

    public async Task<Result<IReadOnlyList<CustomerStatementLineDto>>> GetStatementAsync(int customerId, DateTime? from, DateTime? to, CancellationToken ct = default)
    {
        var customer = await _uow.Customers.GetByIdAsync(customerId, ct);
        if (customer == null) return Result<IReadOnlyList<CustomerStatementLineDto>>.Fail("التاجر غير موجود");

        var lines = new List<CustomerStatementLineDto>();
        decimal balance = 0;

        var invoices = (await _uow.Invoices.FindAsync(i => i.CustomerId == customerId, ct))
            .Where(i => (!from.HasValue || i.InvoiceDate >= from) && (!to.HasValue || i.InvoiceDate <= to))
            .OrderBy(i => i.InvoiceDate);

        foreach (var inv in invoices)
        {
            balance += inv.Total;
            lines.Add(new CustomerStatementLineDto
            {
                Date = inv.InvoiceDate,
                Type = "فاتورة",
                Reference = inv.InvoiceNumber,
                Debit = inv.Total,
                Credit = 0,
                Balance = balance
            });
            if (inv.PaidAmount > 0)
            {
                balance -= inv.PaidAmount;
                lines.Add(new CustomerStatementLineDto
                {
                    Date = inv.InvoiceDate,
                    Type = "دفعة مع الفاتورة",
                    Reference = inv.InvoiceNumber,
                    Debit = 0,
                    Credit = inv.PaidAmount,
                    Balance = balance
                });
            }
        }

        var payments = (await _uow.CustomerPayments.FindAsync(p => p.CustomerId == customerId, ct))
            .Where(p => (!from.HasValue || p.PaymentDate >= from) && (!to.HasValue || p.PaymentDate <= to))
            .OrderBy(p => p.PaymentDate);

        foreach (var pay in payments)
        {
            balance -= pay.Amount;
            lines.Add(new CustomerStatementLineDto
            {
                Date = pay.PaymentDate,
                Type = "دفعة",
                Reference = pay.Reference ?? "",
                Debit = 0,
                Credit = pay.Amount,
                Balance = balance
            });
        }

        return Result<IReadOnlyList<CustomerStatementLineDto>>.Ok(lines.OrderBy(l => l.Date).ToList());
    }

    public async Task<Result<IReadOnlyList<InvoiceListDto>>> GetInvoicesAsync(int? representativeId = null, CancellationToken ct = default)
    {
        var invoices = await _uow.Invoices.GetAllAsync(ct);
        if (representativeId.HasValue)
            invoices = invoices.Where(i => i.RepresentativeId == representativeId.Value).ToList();

        var customers = (await _uow.Customers.GetAllAsync(ct)).ToDictionary(c => c.Id, c => c.Name);
        var reps = (await _uow.Representatives.GetAllAsync(ct)).ToDictionary(r => r.Id, r => r.Name);
        var items = await _uow.InvoiceItems.GetAllAsync(ct);
        var products = (await _uow.Products.GetAllAsync(ct)).ToDictionary(p => p.Id, p => p.Name);

        var list = invoices.OrderByDescending(i => i.InvoiceDate).Select(i => new InvoiceListDto
        {
            Id = i.Id,
            InvoiceNumber = i.InvoiceNumber,
            InvoiceDate = i.InvoiceDate,
            CustomerId = i.CustomerId,
            CustomerName = customers.GetValueOrDefault(i.CustomerId, ""),
            RepresentativeId = i.RepresentativeId,
            RepresentativeName = i.RepresentativeId.HasValue ? reps.GetValueOrDefault(i.RepresentativeId.Value, "") : null,
            SubTotal = i.SubTotal,
            Discount = i.Discount,
            Total = i.Total,
            PaidAmount = i.PaidAmount,
            Remaining = i.Total - i.PaidAmount,
            PaymentMethod = i.PaymentMethod,
            PaymentMethodLabel = PaymentLabel(i.PaymentMethod),
            Status = i.Status.ToString(),
            Notes = i.Notes,
            Items = items.Where(x => x.InvoiceId == i.Id).Select(x => new InvoiceItemListDto
            {
                ProductId = x.ProductId,
                ProductName = products.GetValueOrDefault(x.ProductId, ""),
                Quantity = x.Quantity,
                UnitPrice = x.UnitPrice,
                TotalPrice = x.Quantity * x.UnitPrice
            }).ToList()
        }).ToList();

        return Result<IReadOnlyList<InvoiceListDto>>.Ok(list);
    }

    public async Task<Result<InvoiceListDto>> GetInvoiceByIdAsync(int id, CancellationToken ct = default)
    {
        var all = await GetInvoicesAsync(null, ct);
        if (!all.Success) return Result<InvoiceListDto>.Fail(all.Error!);
        var inv = all.Data!.FirstOrDefault(i => i.Id == id);
        return inv == null ? Result<InvoiceListDto>.Fail("الفاتورة غير موجودة") : Result<InvoiceListDto>.Ok(inv);
    }

    public async Task<Result<byte[]>> ExportInvoiceAsync(int id, string format, CancellationToken ct = default)
    {
        var result = await GetInvoiceByIdAsync(id, ct);
        if (!result.Success) return Result<byte[]>.Fail(result.Error!);
        var inv = result.Data!;

        format = (format ?? "pdf").Trim().ToLowerInvariant();
        if (format is "xlsx" or "excel")
        {
            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("فاتورة");
            ws.Cell(1, 1).Value = "رقم الفاتورة";
            ws.Cell(1, 2).Value = inv.InvoiceNumber;
            ws.Cell(2, 1).Value = "التاجر";
            ws.Cell(2, 2).Value = inv.CustomerName;
            ws.Cell(3, 1).Value = "المندوب";
            ws.Cell(3, 2).Value = inv.RepresentativeName ?? "—";
            ws.Cell(4, 1).Value = "التاريخ";
            ws.Cell(4, 2).Value = inv.InvoiceDate.ToString("yyyy-MM-dd HH:mm");
            ws.Cell(5, 1).Value = "طريقة الدفع";
            ws.Cell(5, 2).Value = inv.PaymentMethodLabel;
            ws.Cell(7, 1).Value = "المنتج";
            ws.Cell(7, 2).Value = "الكمية";
            ws.Cell(7, 3).Value = "السعر";
            ws.Cell(7, 4).Value = "الإجمالي";
            var row = 8;
            foreach (var item in inv.Items)
            {
                ws.Cell(row, 1).Value = item.ProductName;
                ws.Cell(row, 2).Value = item.Quantity;
                ws.Cell(row, 3).Value = item.UnitPrice;
                ws.Cell(row, 4).Value = item.TotalPrice;
                row++;
            }
            ws.Cell(row + 1, 3).Value = "الإجمالي";
            ws.Cell(row + 1, 4).Value = inv.Total;
            ws.Cell(row + 2, 3).Value = "مدفوع";
            ws.Cell(row + 2, 4).Value = inv.PaidAmount;
            ws.Cell(row + 3, 3).Value = "متبقي";
            ws.Cell(row + 3, 4).Value = inv.Remaining;
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return Result<byte[]>.Ok(stream.ToArray());
        }

        var pdfBytes = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.Header().Text($"فاتورة {inv.InvoiceNumber}").FontSize(18).Bold();
                page.Content().Column(col =>
                {
                    col.Item().Text($"التاجر: {inv.CustomerName}");
                    col.Item().Text($"المندوب: {inv.RepresentativeName ?? "—"}");
                    col.Item().Text($"التاريخ: {inv.InvoiceDate:yyyy-MM-dd HH:mm}");
                    col.Item().Text($"طريقة الدفع: {inv.PaymentMethodLabel}");
                    col.Item().PaddingTop(10).Table(table =>
                    {
                        table.ColumnsDefinition(c =>
                        {
                            c.RelativeColumn(3);
                            c.RelativeColumn();
                            c.RelativeColumn();
                            c.RelativeColumn();
                        });
                        table.Header(h =>
                        {
                            h.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text("المنتج").Bold();
                            h.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text("الكمية").Bold();
                            h.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text("السعر").Bold();
                            h.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text("الإجمالي").Bold();
                        });
                        foreach (var item in inv.Items)
                        {
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text(item.ProductName);
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text(item.Quantity.ToString("0.###"));
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text(item.UnitPrice.ToString("0.00"));
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text(item.TotalPrice.ToString("0.00"));
                        }
                    });
                    col.Item().PaddingTop(10).Text($"الإجمالي: {inv.Total:0.00}");
                    col.Item().Text($"مدفوع: {inv.PaidAmount:0.00}");
                    col.Item().Text($"متبقي: {inv.Remaining:0.00}");
                });
            });
        }).GeneratePdf();

        return Result<byte[]>.Ok(pdfBytes);
    }

    public static string PaymentLabel(PaymentMethod method) => method switch
    {
        PaymentMethod.Cash => "كاش",
        PaymentMethod.InstaPay => "انستا باي",
        PaymentMethod.Instant => "دفع لحظي",
        PaymentMethod.Credit => "آجل",
        _ => method.ToString()
    };

    private static CustomerDto Map(Customer c) => new()
    {
        Id = c.Id,
        Name = c.Name,
        Phone = c.Phone,
        Address = c.Address,
        Balance = c.Balance,
        CreditLimit = c.CreditLimit,
        IsActive = c.IsActive,
        Notes = c.Notes
    };
}
