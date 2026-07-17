using WDMS.Application.Common;
using WDMS.Application.DTOs;
using WDMS.Application.Interfaces;
using WDMS.Domain.Entities;
using WDMS.Domain.Enums;

namespace WDMS.Application.Services;

public class RawMaterialService : IRawMaterialService
{
    private readonly IUnitOfWork _uow;

    public RawMaterialService(IUnitOfWork uow) => _uow = uow;

    public async Task<Result<IReadOnlyList<RawMaterialDto>>> GetAllAsync(string? search = null, CancellationToken ct = default)
    {
        var items = await _uow.RawMaterials.GetAllAsync(ct);
        var query = items.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
                || x.Code.Contains(search, StringComparison.OrdinalIgnoreCase));

        return Result<IReadOnlyList<RawMaterialDto>>.Ok(query.Select(Map).OrderBy(x => x.Name).ToList());
    }

    public async Task<Result<RawMaterialDto>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await _uow.RawMaterials.GetByIdAsync(id, ct);
        return entity == null ? Result<RawMaterialDto>.Fail("الخامة غير موجودة") : Result<RawMaterialDto>.Ok(Map(entity));
    }

    public async Task<Result<RawMaterialDto>> CreateAsync(RawMaterialCreateUpdateDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Name)) return Result<RawMaterialDto>.Fail("اسم الخامة مطلوب");
        if (string.IsNullOrWhiteSpace(dto.Code)) return Result<RawMaterialDto>.Fail("كود الخامة مطلوب");
        if (dto.CurrentQuantity < 0) return Result<RawMaterialDto>.Fail("الكمية لا يمكن أن تكون سالبة");

        if (await _uow.RawMaterials.ExistsAsync(x => x.Code == dto.Code, ct))
            return Result<RawMaterialDto>.Fail("كود الخامة مستخدم مسبقاً");

        var entity = new RawMaterial
        {
            Name = dto.Name.Trim(),
            Code = dto.Code.Trim(),
            CurrentQuantity = dto.CurrentQuantity,
            Unit = string.IsNullOrWhiteSpace(dto.Unit) ? "قطعة" : dto.Unit.Trim(),
            Notes = dto.Notes
        };

        await _uow.RawMaterials.AddAsync(entity, ct);

        if (dto.CurrentQuantity > 0)
        {
            await _uow.RawMaterialTransactions.AddAsync(new RawMaterialTransaction
            {
                RawMaterial = entity,
                Type = TransactionType.In,
                Quantity = dto.CurrentQuantity,
                QuantityBefore = 0,
                QuantityAfter = dto.CurrentQuantity,
                Reference = "رصيد افتتاحي",
                TransactionDate = DateTime.Now
            }, ct);
        }

        await _uow.SaveChangesAsync(ct);
        return Result<RawMaterialDto>.Ok(Map(entity));
    }

    public async Task<Result<RawMaterialDto>> UpdateAsync(int id, RawMaterialCreateUpdateDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Name)) return Result<RawMaterialDto>.Fail("اسم الخامة مطلوب");
        if (string.IsNullOrWhiteSpace(dto.Code)) return Result<RawMaterialDto>.Fail("كود الخامة مطلوب");

        var entity = await _uow.RawMaterials.GetByIdAsync(id, ct);
        if (entity == null) return Result<RawMaterialDto>.Fail("الخامة غير موجودة");

        if (await _uow.RawMaterials.ExistsAsync(x => x.Code == dto.Code && x.Id != id, ct))
            return Result<RawMaterialDto>.Fail("كود الخامة مستخدم مسبقاً");

        entity.Name = dto.Name.Trim();
        entity.Code = dto.Code.Trim();
        entity.Unit = string.IsNullOrWhiteSpace(dto.Unit) ? "قطعة" : dto.Unit.Trim();
        entity.Notes = dto.Notes;
        await _uow.RawMaterials.UpdateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return Result<RawMaterialDto>.Ok(Map(entity));
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        await _uow.RawMaterials.DeleteAsync(id, ct);
        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }

    public async Task<Result> AddQuantityAsync(int id, RawMaterialQuantityDto dto, CancellationToken ct = default)
    {
        if (dto.Quantity <= 0) return Result.Fail("الكمية يجب أن تكون أكبر من صفر");

        var entity = await _uow.RawMaterials.GetByIdAsync(id, ct);
        if (entity == null) return Result.Fail("الخامة غير موجودة");

        var before = entity.CurrentQuantity;
        var after = before + dto.Quantity;
        entity.CurrentQuantity = after;
        await _uow.RawMaterials.UpdateAsync(entity, ct);
        await _uow.RawMaterialTransactions.AddAsync(new RawMaterialTransaction
        {
            RawMaterialId = id,
            Type = TransactionType.In,
            Quantity = dto.Quantity,
            QuantityBefore = before,
            QuantityAfter = after,
            Reference = dto.Reference ?? "إضافة كمية",
            Notes = dto.Notes,
            TransactionDate = DateTime.Now
        }, ct);
        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }

    public async Task<Result> AdjustQuantityAsync(int id, RawMaterialQuantityDto dto, CancellationToken ct = default)
    {
        if (dto.Quantity < 0) return Result.Fail("الكمية لا يمكن أن تكون سالبة");

        var entity = await _uow.RawMaterials.GetByIdAsync(id, ct);
        if (entity == null) return Result.Fail("الخامة غير موجودة");

        var before = entity.CurrentQuantity;
        entity.CurrentQuantity = dto.Quantity;
        await _uow.RawMaterials.UpdateAsync(entity, ct);
        await _uow.RawMaterialTransactions.AddAsync(new RawMaterialTransaction
        {
            RawMaterialId = id,
            Type = TransactionType.Adjustment,
            Quantity = dto.Quantity,
            QuantityBefore = before,
            QuantityAfter = dto.Quantity,
            Reference = dto.Reference ?? "تسوية كمية",
            Notes = dto.Notes,
            TransactionDate = DateTime.Now
        }, ct);
        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }

    private static RawMaterialDto Map(RawMaterial x) => new()
    {
        Id = x.Id,
        Name = x.Name,
        Code = x.Code,
        CurrentQuantity = x.CurrentQuantity,
        Unit = x.Unit,
        Notes = x.Notes
    };
}
