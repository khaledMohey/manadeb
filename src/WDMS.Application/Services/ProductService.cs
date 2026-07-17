using FluentValidation;
using WDMS.Application.Common;
using WDMS.Application.DTOs;
using WDMS.Application.Interfaces;
using WDMS.Application.Validators;
using WDMS.Domain.Entities;
using WDMS.Domain.Enums;

namespace WDMS.Application.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _uow;
    private readonly ProductCreateUpdateValidator _validator = new();

    public ProductService(IUnitOfWork uow) => _uow = uow;

    public async Task<Result<IReadOnlyList<ProductDto>>> GetAllAsync(string? search = null, CancellationToken ct = default)
    {
        var products = await _uow.Products.GetAllAsync(ct);
        var query = products.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
                || p.Code.Contains(search, StringComparison.OrdinalIgnoreCase));

        var valuations = await GetBatchValuationsAsync(ct);
        return Result<IReadOnlyList<ProductDto>>.Ok(
            query.Select(p => Map(p, valuations)).OrderBy(p => p.Name).ToList());
    }

    public async Task<Result<ProductDto>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var p = await _uow.Products.GetByIdAsync(id, ct);
        if (p == null) return Result<ProductDto>.Fail("المنتج غير موجود");
        var valuations = await GetBatchValuationsAsync(ct);
        return Result<ProductDto>.Ok(Map(p, valuations));
    }

    public async Task<Result<ProductDto>> CreateAsync(ProductCreateUpdateDto dto, CancellationToken ct = default)
    {
        var validation = await _validator.ValidateAsync(dto, ct);
        if (!validation.IsValid) return Result<ProductDto>.Fail(string.Join(" | ", validation.Errors.Select(e => e.ErrorMessage)));

        if (await _uow.Products.ExistsAsync(p => p.Code == dto.Code, ct))
            return Result<ProductDto>.Fail("كود المنتج مستخدم مسبقاً");

        var entity = new Product
        {
            Name = dto.Name,
            Code = dto.Code,
            CurrentQuantity = 0,
            SalePrice = dto.SalePrice,
            PurchasePrice = dto.PurchasePrice,
            Unit = dto.Unit,
            MinimumStock = dto.MinimumStock,
            Notes = dto.Notes
        };
        await _uow.Products.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return Result<ProductDto>.Ok(Map(entity));
    }

    public async Task<Result<ProductDto>> UpdateAsync(int id, ProductCreateUpdateDto dto, CancellationToken ct = default)
    {
        var validation = await _validator.ValidateAsync(dto, ct);
        if (!validation.IsValid) return Result<ProductDto>.Fail(string.Join(" | ", validation.Errors.Select(e => e.ErrorMessage)));

        var entity = await _uow.Products.GetByIdAsync(id, ct);
        if (entity == null) return Result<ProductDto>.Fail("المنتج غير موجود");

        if (await _uow.Products.ExistsAsync(p => p.Code == dto.Code && p.Id != id, ct))
            return Result<ProductDto>.Fail("كود المنتج مستخدم مسبقاً");

        entity.Name = dto.Name;
        entity.Code = dto.Code;
        entity.SalePrice = dto.SalePrice;
        entity.PurchasePrice = dto.PurchasePrice;
        entity.Unit = dto.Unit;
        entity.MinimumStock = dto.MinimumStock;
        entity.Notes = dto.Notes;
        await _uow.Products.UpdateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return Result<ProductDto>.Ok(Map(entity));
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        await _uow.Products.DeleteAsync(id, ct);
        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }

    public async Task<Result> RecordTransactionAsync(int productId, TransactionType type, decimal quantity, string? reference, string? notes, CancellationToken ct = default)
    {
        if (quantity <= 0) return Result.Fail("الكمية يجب أن تكون أكبر من صفر");

        var product = await _uow.Products.GetByIdAsync(productId, ct);
        if (product == null) return Result.Fail("المنتج غير موجود");

        var before = product.CurrentQuantity;
        decimal after = type switch
        {
            TransactionType.In => before + quantity,
            TransactionType.Out => before - quantity,
            TransactionType.Adjustment => quantity,
            _ => before
        };

        if (type == TransactionType.Out && after < 0)
            return Result.Fail("الكمية غير كافية في المخزن");

        product.CurrentQuantity = after;
        await _uow.Products.UpdateAsync(product, ct);

        await _uow.InventoryTransactions.AddAsync(new InventoryTransaction
        {
            ProductId = productId,
            Type = type,
            Quantity = quantity,
            QuantityBefore = before,
            QuantityAfter = after,
            Reference = reference,
            Notes = notes,
            TransactionDate = DateTime.Now
        }, ct);

        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }

    public async Task<Result<IReadOnlyList<ProductDto>>> GetLowStockAsync(CancellationToken ct = default)
    {
        var products = await _uow.Products.GetAllAsync(ct);
        var valuations = await GetBatchValuationsAsync(ct);
        return Result<IReadOnlyList<ProductDto>>.Ok(
            products.Where(p => p.IsLowStock).Select(p => Map(p, valuations)).ToList());
    }

    public async Task<Result<ProductBatchDto>> AddBatchAsync(int productId, ProductBatchCreateDto dto, CancellationToken ct = default)
    {
        if (dto.Quantity <= 0) return Result<ProductBatchDto>.Fail("كمية الدفعة يجب أن تكون أكبر من صفر");
        if (dto.UnitCost < 0) return Result<ProductBatchDto>.Fail("سعر التكلفة لا يمكن أن يكون سالباً");
        if (dto.SalePrice < 0) return Result<ProductBatchDto>.Fail("سعر البيع لا يمكن أن يكون سالباً");

        var product = await _uow.Products.GetByIdAsync(productId, ct);
        if (product == null) return Result<ProductBatchDto>.Fail("المنتج غير موجود");

        var materials = dto.ConsumeRawMaterials
            ? (dto.Materials ?? []).Where(m => m.RawMaterialId > 0 && m.Quantity > 0).ToList()
            : [];

        if (dto.ConsumeRawMaterials && materials.Count == 0)
            return Result<ProductBatchDto>.Fail("حدد خامات وكميات للاستهلاك أو ألغِ خيار السحب من الخامات");

        var rawMaterials = new Dictionary<int, RawMaterial>();
        foreach (var material in materials)
        {
            var raw = await _uow.RawMaterials.GetByIdAsync(material.RawMaterialId, ct);
            if (raw == null) return Result<ProductBatchDto>.Fail($"الخامة رقم {material.RawMaterialId} غير موجودة");
            if (raw.CurrentQuantity < material.Quantity)
                return Result<ProductBatchDto>.Fail($"كمية الخامة {raw.Name} غير كافية (المتاح: {raw.CurrentQuantity})");
            rawMaterials[raw.Id] = raw;
        }

        foreach (var material in materials)
        {
            var raw = rawMaterials[material.RawMaterialId];
            var before = raw.CurrentQuantity;
            var after = before - material.Quantity;
            raw.CurrentQuantity = after;
            await _uow.RawMaterials.UpdateAsync(raw, ct);
            await _uow.RawMaterialTransactions.AddAsync(new RawMaterialTransaction
            {
                RawMaterialId = raw.Id,
                Type = TransactionType.Out,
                Quantity = material.Quantity,
                QuantityBefore = before,
                QuantityAfter = after,
                Reference = $"دفعة منتج {product.Name}",
                TransactionDate = DateTime.Now
            }, ct);
        }

        var batch = new ProductBatch
        {
            ProductId = productId,
            BatchNumber = $"BAT-{DateTime.Now:yyyyMMddHHmmssfff}-{productId}-{Random.Shared.Next(100,999)}",
            Quantity = dto.Quantity,
            RemainingQuantity = dto.Quantity,
            UnitCost = dto.UnitCost,
            SalePrice = dto.SalePrice,
            ProductionDate = dto.ProductionDate ?? DateTime.Now,
            Notes = dto.Notes
        };
        await _uow.ProductBatches.AddAsync(batch, ct);
        await _uow.SaveChangesAsync(ct);

        foreach (var material in materials)
        {
            await _uow.ProductBatchMaterials.AddAsync(new ProductBatchMaterial
            {
                ProductBatchId = batch.Id,
                RawMaterialId = material.RawMaterialId,
                Quantity = material.Quantity
            }, ct);
        }

        var productBefore = product.CurrentQuantity;
        product.CurrentQuantity += dto.Quantity;
        product.PurchasePrice = dto.UnitCost;
        product.SalePrice = dto.SalePrice;
        await _uow.Products.UpdateAsync(product, ct);

        await _uow.InventoryTransactions.AddAsync(new InventoryTransaction
        {
            ProductId = productId,
            Type = TransactionType.In,
            Quantity = dto.Quantity,
            QuantityBefore = productBefore,
            QuantityAfter = product.CurrentQuantity,
            Reference = batch.BatchNumber,
            Notes = "إضافة دفعة للمخزن",
            TransactionDate = DateTime.Now
        }, ct);

        await _uow.SaveChangesAsync(ct);
        return Result<ProductBatchDto>.Ok(await MapBatchAsync(batch.Id, ct));
    }

    public async Task<Result<IReadOnlyList<ProductBatchDto>>> GetBatchesAsync(int productId, CancellationToken ct = default)
    {
        var product = await _uow.Products.GetByIdAsync(productId, ct);
        if (product == null) return Result<IReadOnlyList<ProductBatchDto>>.Fail("المنتج غير موجود");

        var batches = (await _uow.ProductBatches.FindAsync(b => b.ProductId == productId, ct))
            .OrderByDescending(b => b.ProductionDate)
            .ThenByDescending(b => b.Id)
            .ToList();

        var materials = await _uow.ProductBatchMaterials.GetAllAsync(ct);
        var raws = (await _uow.RawMaterials.GetAllAsync(ct)).ToDictionary(r => r.Id);

        var list = batches.Select(b => new ProductBatchDto
        {
            Id = b.Id,
            ProductId = b.ProductId,
            ProductName = product.Name,
            BatchNumber = b.BatchNumber,
            Quantity = b.Quantity,
            RemainingQuantity = b.RemainingQuantity,
            UnitCost = b.UnitCost,
            SalePrice = b.SalePrice,
            ProductionDate = b.ProductionDate,
            Notes = b.Notes,
            Materials = materials.Where(m => m.ProductBatchId == b.Id).Select(m =>
            {
                raws.TryGetValue(m.RawMaterialId, out var raw);
                return new ProductBatchMaterialDto
                {
                    RawMaterialId = m.RawMaterialId,
                    RawMaterialName = raw?.Name ?? $"#{m.RawMaterialId}",
                    RawMaterialUnit = raw?.Unit ?? "",
                    Quantity = m.Quantity
                };
            }).ToList()
        }).ToList();

        return Result<IReadOnlyList<ProductBatchDto>>.Ok(list);
    }

    private async Task<ProductBatchDto> MapBatchAsync(int batchId, CancellationToken ct)
    {
        var batch = await _uow.ProductBatches.GetByIdAsync(batchId, ct)
            ?? throw new InvalidOperationException("الدفعة غير موجودة");
        var result = await GetBatchesAsync(batch.ProductId, ct);
        return result.Data!.First(b => b.Id == batchId);
    }

    private async Task<Dictionary<int, (decimal Sale, decimal Cost)>> GetBatchValuationsAsync(CancellationToken ct)
    {
        var batches = await _uow.ProductBatches.GetAllAsync(ct);
        return batches
            .Where(b => b.RemainingQuantity > 0)
            .GroupBy(b => b.ProductId)
            .ToDictionary(
                g => g.Key,
                g => (
                    Sale: g.Sum(b => b.RemainingQuantity * b.SalePrice),
                    Cost: g.Sum(b => b.RemainingQuantity * b.UnitCost)
                ));
    }

    private static ProductDto Map(Product p, Dictionary<int, (decimal Sale, decimal Cost)>? valuations = null)
    {
        valuations ??= new Dictionary<int, (decimal Sale, decimal Cost)>();
        valuations.TryGetValue(p.Id, out var value);
        return new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            Code = p.Code,
            CurrentQuantity = p.CurrentQuantity,
            SalePrice = p.SalePrice,
            PurchasePrice = p.PurchasePrice,
            Unit = p.Unit,
            MinimumStock = p.MinimumStock,
            IsLowStock = p.IsLowStock,
            Notes = p.Notes,
            InventorySaleValue = value.Sale,
            InventoryCostValue = value.Cost
        };
    }
}
