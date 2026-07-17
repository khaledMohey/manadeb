using WDMS.Application.Common;
using WDMS.Application.DTOs;

namespace WDMS.Application.Interfaces;

public interface IRepresentativeService
{
    Task<Result<IReadOnlyList<RepresentativeDto>>> GetAllAsync(CancellationToken ct = default);
    Task<Result<RepresentativeDto>> CreateAsync(RepresentativeDto dto, CancellationToken ct = default);
    Task<Result<RepresentativeDto>> UpdateAsync(int id, RepresentativeDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<RepresentativeStockDto>>> GetStockAsync(int representativeId, CancellationToken ct = default);
}
