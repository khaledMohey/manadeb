using WDMS.Application.Common;
using WDMS.Application.DTOs;
using WDMS.Application.Interfaces;
using WDMS.Domain.Entities;

namespace WDMS.Application.Services;

public class RepresentativeService : IRepresentativeService
{
    private readonly IUnitOfWork _uow;
    private readonly IAuthService _auth;

    public RepresentativeService(IUnitOfWork uow, IAuthService auth)
    {
        _uow = uow;
        _auth = auth;
    }

    public async Task<Result<IReadOnlyList<RepresentativeDto>>> GetAllAsync(CancellationToken ct = default)
    {
        var list = await _uow.Representatives.GetAllAsync(ct);
        var users = await _uow.AppUsers.GetAllAsync(ct);
        var userByRep = users.Where(u => u.RepresentativeId.HasValue)
            .ToDictionary(u => u.RepresentativeId!.Value, u => u.Username);

        return Result<IReadOnlyList<RepresentativeDto>>.Ok(list.Select(r =>
        {
            var dto = Map(r);
            dto.HasLogin = userByRep.ContainsKey(r.Id);
            dto.Username = userByRep.GetValueOrDefault(r.Id);
            return dto;
        }).OrderBy(r => r.Name).ToList());
    }

    public async Task<Result<RepresentativeDto>> CreateAsync(RepresentativeDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Name)) return Result<RepresentativeDto>.Fail("اسم المندوب مطلوب");

        var entity = new Representative
        {
            Name = dto.Name,
            Phone = dto.Phone,
            Address = dto.Address,
            HourlyRate = dto.HourlyRate,
            IsActive = dto.IsActive
        };
        await _uow.Representatives.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);

        if (!string.IsNullOrWhiteSpace(dto.Username) && !string.IsNullOrWhiteSpace(dto.Password))
        {
            var login = await _auth.CreateOrUpdateRepUserAsync(new CreateRepUserDto
            {
                RepresentativeId = entity.Id,
                Username = dto.Username,
                Password = dto.Password
            }, ct);
            if (!login.Success) return Result<RepresentativeDto>.Fail(login.Error!);
        }

        var mapped = Map(entity);
        mapped.HasLogin = !string.IsNullOrWhiteSpace(dto.Username);
        mapped.Username = dto.Username;
        return Result<RepresentativeDto>.Ok(mapped);
    }

    public async Task<Result<RepresentativeDto>> UpdateAsync(int id, RepresentativeDto dto, CancellationToken ct = default)
    {
        var entity = await _uow.Representatives.GetByIdAsync(id, ct);
        if (entity == null) return Result<RepresentativeDto>.Fail("المندوب غير موجود");

        entity.Name = dto.Name;
        entity.Phone = dto.Phone;
        entity.Address = dto.Address;
        entity.HourlyRate = dto.HourlyRate;
        entity.IsActive = dto.IsActive;
        await _uow.Representatives.UpdateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);

        if (!string.IsNullOrWhiteSpace(dto.Username) && !string.IsNullOrWhiteSpace(dto.Password))
        {
            var login = await _auth.CreateOrUpdateRepUserAsync(new CreateRepUserDto
            {
                RepresentativeId = id,
                Username = dto.Username,
                Password = dto.Password
            }, ct);
            if (!login.Success) return Result<RepresentativeDto>.Fail(login.Error!);
        }

        var mapped = Map(entity);
        mapped.Username = dto.Username;
        mapped.HasLogin = (await _uow.AppUsers.FindAsync(u => u.RepresentativeId == id, ct)).Any();
        return Result<RepresentativeDto>.Ok(mapped);
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        await _uow.Representatives.DeleteAsync(id, ct);
        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }

    public async Task<Result<IReadOnlyList<RepresentativeStockDto>>> GetStockAsync(int representativeId, CancellationToken ct = default)
    {
        var stocks = (await _uow.RepresentativeStocks.FindAsync(s => s.RepresentativeId == representativeId && s.Quantity > 0, ct))
            .OrderBy(s => s.Id)
            .ToList();
        var products = (await _uow.Products.GetAllAsync(ct)).ToDictionary(p => p.Id);
        var list = stocks.Select(s =>
        {
            products.TryGetValue(s.ProductId, out var p);
            return new RepresentativeStockDto
            {
                Id = s.Id,
                ProductId = s.ProductId,
                ProductName = p?.Name ?? $"#{s.ProductId}",
                ProductCode = p?.Code ?? "",
                Unit = p?.Unit ?? "",
                ProductBatchId = s.ProductBatchId,
                BatchNumber = s.BatchNumber,
                Quantity = s.Quantity,
                UnitCost = s.UnitCost,
                SalePrice = s.SalePrice > 0 ? s.SalePrice : (p?.SalePrice ?? 0)
            };
        }).ToList();
        return Result<IReadOnlyList<RepresentativeStockDto>>.Ok(list);
    }

    private static RepresentativeDto Map(Representative r) => new()
    {
        Id = r.Id,
        Name = r.Name,
        Phone = r.Phone,
        Address = r.Address,
        HourlyRate = r.HourlyRate,
        IsActive = r.IsActive
    };
}
