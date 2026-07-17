using WDMS.Application.Common;
using WDMS.Application.DTOs;
using WDMS.Application.Interfaces;
using WDMS.Domain.Entities;
using WDMS.Domain.Enums;

namespace WDMS.Application.Services;

public class DeliveryService : IDeliveryService
{
    private readonly IUnitOfWork _uow;

    public DeliveryService(IUnitOfWork uow) => _uow = uow;

    public async Task<Result<DeliveryDto>> CreateDeliveryAsync(int representativeId, List<DeliveryItemDto> items, string? notes, CancellationToken ct = default)
    {
        if (items == null || items.Count == 0) return Result<DeliveryDto>.Fail("يجب إضافة منتج واحد على الأقل");

        var rep = await _uow.Representatives.GetByIdAsync(representativeId, ct);
        if (rep == null) return Result<DeliveryDto>.Fail("المندوب غير موجود");

        decimal total = 0;
        var deliveryLines = new List<(int ProductId, decimal Quantity, decimal UnitPrice, decimal UnitCost, string? BatchNumber)>();

        foreach (var item in items)
        {
            if (item.Quantity <= 0) return Result<DeliveryDto>.Fail("كمية التسليم يجب أن تكون أكبر من صفر");

            var product = await _uow.Products.GetByIdAsync(item.ProductId, ct);
            if (product == null) return Result<DeliveryDto>.Fail($"المنتج {item.ProductId} غير موجود");
            if (product.CurrentQuantity < item.Quantity)
                return Result<DeliveryDto>.Fail($"الكمية غير كافية للمنتج {product.Name}");

            var deductResult = await DeductFromBatchesFifoAsync(product.Id, item.Quantity, product, ct);
            if (!deductResult.Success) return Result<DeliveryDto>.Fail(deductResult.Error!);

            var before = product.CurrentQuantity;
            product.CurrentQuantity -= item.Quantity;
            await _uow.Products.UpdateAsync(product, ct);
            await _uow.InventoryTransactions.AddAsync(new InventoryTransaction
            {
                ProductId = product.Id,
                Type = TransactionType.Out,
                Quantity = item.Quantity,
                QuantityBefore = before,
                QuantityAfter = product.CurrentQuantity,
                Reference = "تسليم مندوب",
                TransactionDate = DateTime.Now
            }, ct);

            foreach (var alloc in deductResult.Data!)
            {
                await AddRepStockLotAsync(representativeId, product.Id, alloc, ct);
                deliveryLines.Add((product.Id, alloc.Quantity, alloc.SalePrice, alloc.UnitCost, alloc.BatchNumber));
                total += alloc.Quantity * alloc.SalePrice;
            }
        }

        var delivery = new RepresentativeDelivery
        {
            RepresentativeId = representativeId,
            DeliveryNumber = $"DLV-{DateTime.Now:yyyyMMddHHmmss}",
            DeliveryDate = DateTime.Now,
            TotalValue = total,
            Status = DeliveryStatus.Open,
            Notes = notes
        };
        await _uow.Deliveries.AddAsync(delivery, ct);
        await _uow.SaveChangesAsync(ct);

        foreach (var line in deliveryLines)
        {
            await _uow.DeliveryItems.AddAsync(new RepresentativeDeliveryItem
            {
                DeliveryId = delivery.Id,
                ProductId = line.ProductId,
                Quantity = line.Quantity,
                UnitPrice = line.UnitPrice
            }, ct);
        }
        await _uow.SaveChangesAsync(ct);

        return Result<DeliveryDto>.Ok(await MapDeliveryAsync(delivery.Id, ct));
    }

    public async Task<Result<IReadOnlyList<DeliveryDto>>> GetDeliveriesAsync(int? repId = null, CancellationToken ct = default)
    {
        var all = await _uow.Deliveries.GetAllAsync(ct);
        if (repId.HasValue) all = all.Where(d => d.RepresentativeId == repId.Value).ToList();
        var reps = (await _uow.Representatives.GetAllAsync(ct)).ToDictionary(r => r.Id, r => r.Name);
        var items = await _uow.DeliveryItems.GetAllAsync(ct);
        var products = (await _uow.Products.GetAllAsync(ct)).ToDictionary(p => p.Id, p => p.Name);

        var list = all.OrderByDescending(d => d.DeliveryDate).Select(d => new DeliveryDto
        {
            Id = d.Id,
            DeliveryNumber = d.DeliveryNumber,
            RepresentativeId = d.RepresentativeId,
            RepresentativeName = reps.GetValueOrDefault(d.RepresentativeId, ""),
            DeliveryDate = d.DeliveryDate,
            TotalValue = d.TotalValue,
            CollectedAmount = d.CollectedAmount,
            Status = d.Status.ToString(),
            Items = items.Where(i => i.DeliveryId == d.Id).Select(i => new DeliveryItemDto
            {
                ProductId = i.ProductId,
                ProductName = products.GetValueOrDefault(i.ProductId, ""),
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                TotalPrice = i.Quantity * i.UnitPrice
            }).ToList()
        }).ToList();

        return Result<IReadOnlyList<DeliveryDto>>.Ok(list);
    }

    public async Task<Result<ReturnResultDto>> SettleReturnAsync(ReturnSettlementDto dto, CancellationToken ct = default)
    {
        var delivery = await _uow.Deliveries.GetByIdAsync(dto.DeliveryId, ct);
        if (delivery == null) return Result<ReturnResultDto>.Fail("إذن التسليم غير موجود");
        if (delivery.Status != DeliveryStatus.Open) return Result<ReturnResultDto>.Fail("تم تسوية هذا الإذن مسبقاً");

        var deliveryItems = (await _uow.DeliveryItems.FindAsync(i => i.DeliveryId == dto.DeliveryId, ct)).ToList();
        decimal returnedValue = 0, soldValue = 0;

        var ret = new RepresentativeReturn
        {
            DeliveryId = dto.DeliveryId,
            ReturnDate = DateTime.Now,
            CollectedAmount = dto.CollectedAmount,
            Notes = dto.Notes
        };
        await _uow.Returns.AddAsync(ret, ct);
        await _uow.SaveChangesAsync(ct);

        foreach (var di in deliveryItems)
        {
            var input = dto.Items.FirstOrDefault(x => x.ProductId == di.ProductId);
            var returnedQty = input?.ReturnedQuantity ?? 0;
            if (returnedQty > di.Quantity) return Result<ReturnResultDto>.Fail("الكمية المرتجعة أكبر من المسلمة");

            var soldQty = di.Quantity - returnedQty;
            soldValue += soldQty * di.UnitPrice;
            returnedValue += returnedQty * di.UnitPrice;

            if (returnedQty > 0)
            {
                var product = await _uow.Products.GetByIdAsync(di.ProductId, ct);
                if (product != null)
                {
                    product.CurrentQuantity += returnedQty;
                    await _uow.Products.UpdateAsync(product, ct);
                    await RestoreToBatchesFifoAsync(product.Id, returnedQty, ct);
                    await DeductRepStockAsync(delivery.RepresentativeId, di.ProductId, returnedQty, ct);
                    await _uow.InventoryTransactions.AddAsync(new InventoryTransaction
                    {
                        ProductId = product.Id,
                        Type = TransactionType.In,
                        Quantity = returnedQty,
                        QuantityBefore = product.CurrentQuantity - returnedQty,
                        QuantityAfter = product.CurrentQuantity,
                        Reference = "مرتجع مندوب",
                        TransactionDate = DateTime.Now
                    }, ct);
                }
            }

            await _uow.ReturnItems.AddAsync(new RepresentativeReturnItem
            {
                ReturnId = ret.Id,
                ProductId = di.ProductId,
                DeliveredQuantity = di.Quantity,
                ReturnedQuantity = returnedQty,
                UnitPrice = di.UnitPrice
            }, ct);
        }

        ret.ReturnedValue = returnedValue;
        ret.SoldValue = soldValue;
        ret.ShortageOrSurplus = dto.CollectedAmount - soldValue;
        ret.RemainingOnRepresentative = soldValue - dto.CollectedAmount;

        delivery.CollectedAmount = dto.CollectedAmount;
        delivery.Status = DeliveryStatus.Settled;
        await _uow.Deliveries.UpdateAsync(delivery, ct);
        await _uow.Returns.UpdateAsync(ret, ct);
        await _uow.SaveChangesAsync(ct);

        return Result<ReturnResultDto>.Ok(new ReturnResultDto
        {
            SoldValue = soldValue,
            ReturnedValue = returnedValue,
            CollectedAmount = dto.CollectedAmount,
            ShortageOrSurplus = ret.ShortageOrSurplus,
            RemainingOnRepresentative = ret.RemainingOnRepresentative
        });
    }

    public async Task<Result<IReadOnlyList<RepresentativeSummaryDto>>> GetRepresentativeSummariesAsync(CancellationToken ct = default)
    {
        var reps = await _uow.Representatives.GetAllAsync(ct);
        var deliveries = await _uow.Deliveries.GetAllAsync(ct);
        var returns = await _uow.Returns.GetAllAsync(ct);

        var summaries = reps.Select(r =>
        {
            var repDeliveries = deliveries.Where(d => d.RepresentativeId == r.Id).ToList();
            var repReturns = returns.Where(ret => repDeliveries.Select(d => d.Id).Contains(ret.DeliveryId)).ToList();
            return new RepresentativeSummaryDto
            {
                RepresentativeId = r.Id,
                RepresentativeName = r.Name,
                TotalDelivered = repDeliveries.Sum(d => d.TotalValue),
                TotalSold = repReturns.Sum(x => x.SoldValue),
                TotalReturned = repReturns.Sum(x => x.ReturnedValue),
                TotalCollected = repDeliveries.Sum(d => d.CollectedAmount),
                RemainingOnRep = repReturns.Sum(x => x.RemainingOnRepresentative)
            };
        }).ToList();

        return Result<IReadOnlyList<RepresentativeSummaryDto>>.Ok(summaries);
    }

    private sealed record BatchAllocation(
        int? ProductBatchId,
        string? BatchNumber,
        decimal Quantity,
        decimal UnitCost,
        decimal SalePrice);

    private async Task<Result<List<BatchAllocation>>> DeductFromBatchesFifoAsync(
        int productId, decimal quantity, Product product, CancellationToken ct)
    {
        var batches = (await _uow.ProductBatches.ListTrackedAsync(b => b.ProductId == productId && b.RemainingQuantity > 0, ct))
            .OrderBy(b => b.ProductionDate)
            .ThenBy(b => b.Id)
            .ToList();

        var allocations = new List<BatchAllocation>();

        // رصيد بدون دفعات (قديم): يخرج بسعر المنتج الحالي
        if (batches.Count == 0)
        {
            allocations.Add(new BatchAllocation(null, null, quantity, product.PurchasePrice, product.SalePrice));
            return Result<List<BatchAllocation>>.Ok(allocations);
        }

        var availableInBatches = batches.Sum(b => b.RemainingQuantity);
        if (availableInBatches < quantity)
            return Result<List<BatchAllocation>>.Fail("رصيد الدفعات غير كافٍ للمنتج");

        var remaining = quantity;
        foreach (var batch in batches)
        {
            if (remaining <= 0) break;
            var take = Math.Min(batch.RemainingQuantity, remaining);
            batch.RemainingQuantity -= take;
            remaining -= take;
            await _uow.ProductBatches.UpdateAsync(batch, ct);
            allocations.Add(new BatchAllocation(batch.Id, batch.BatchNumber, take, batch.UnitCost, batch.SalePrice));
        }

        return Result<List<BatchAllocation>>.Ok(allocations);
    }

    private async Task RestoreToBatchesFifoAsync(int productId, decimal quantity, CancellationToken ct)
    {
        var batches = (await _uow.ProductBatches.ListTrackedAsync(b => b.ProductId == productId && b.RemainingQuantity < b.Quantity, ct))
            .OrderByDescending(b => b.ProductionDate)
            .ThenByDescending(b => b.Id)
            .ToList();

        var remaining = quantity;
        foreach (var batch in batches)
        {
            if (remaining <= 0) break;
            var room = batch.Quantity - batch.RemainingQuantity;
            if (room <= 0) continue;
            var add = Math.Min(room, remaining);
            batch.RemainingQuantity += add;
            remaining -= add;
            await _uow.ProductBatches.UpdateAsync(batch, ct);
        }
    }

    private async Task AddRepStockLotAsync(int representativeId, int productId, BatchAllocation alloc, CancellationToken ct)
    {
        RepresentativeStock? stock = null;
        if (alloc.ProductBatchId.HasValue)
        {
            stock = (await _uow.RepresentativeStocks.ListTrackedAsync(
                s => s.RepresentativeId == representativeId
                     && s.ProductId == productId
                     && s.ProductBatchId == alloc.ProductBatchId, ct)).FirstOrDefault();
        }
        else
        {
            stock = (await _uow.RepresentativeStocks.ListTrackedAsync(
                s => s.RepresentativeId == representativeId
                     && s.ProductId == productId
                     && s.ProductBatchId == null
                     && s.SalePrice == alloc.SalePrice
                     && s.UnitCost == alloc.UnitCost, ct)).FirstOrDefault();
        }

        if (stock == null)
        {
            await _uow.RepresentativeStocks.AddAsync(new RepresentativeStock
            {
                RepresentativeId = representativeId,
                ProductId = productId,
                ProductBatchId = alloc.ProductBatchId,
                BatchNumber = alloc.BatchNumber,
                Quantity = alloc.Quantity,
                UnitCost = alloc.UnitCost,
                SalePrice = alloc.SalePrice
            }, ct);
        }
        else
        {
            stock.Quantity += alloc.Quantity;
            await _uow.RepresentativeStocks.UpdateAsync(stock, ct);
        }
    }

    private async Task DeductRepStockAsync(int representativeId, int productId, decimal quantity, CancellationToken ct)
    {
        var lots = (await _uow.RepresentativeStocks.ListTrackedAsync(
                s => s.RepresentativeId == representativeId && s.ProductId == productId && s.Quantity > 0, ct))
            .OrderBy(s => s.Id)
            .ToList();

        var remaining = quantity;
        foreach (var lot in lots)
        {
            if (remaining <= 0) break;
            var take = Math.Min(lot.Quantity, remaining);
            lot.Quantity -= take;
            remaining -= take;
            await _uow.RepresentativeStocks.UpdateAsync(lot, ct);
        }
    }

    private async Task<DeliveryDto> MapDeliveryAsync(int id, CancellationToken ct)
    {
        var result = await GetDeliveriesAsync(null, ct);
        return result.Data!.First(d => d.Id == id);
    }
}
