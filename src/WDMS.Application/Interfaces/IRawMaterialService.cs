using WDMS.Application.Common;
using WDMS.Application.DTOs;

namespace WDMS.Application.Interfaces;

public interface IRawMaterialService
{
    Task<Result<IReadOnlyList<RawMaterialDto>>> GetAllAsync(string? search = null, CancellationToken ct = default);
    Task<Result<RawMaterialDto>> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Result<RawMaterialDto>> CreateAsync(RawMaterialCreateUpdateDto dto, CancellationToken ct = default);
    Task<Result<RawMaterialDto>> UpdateAsync(int id, RawMaterialCreateUpdateDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
    Task<Result> AddQuantityAsync(int id, RawMaterialQuantityDto dto, CancellationToken ct = default);
    Task<Result> AdjustQuantityAsync(int id, RawMaterialQuantityDto dto, CancellationToken ct = default);
}
