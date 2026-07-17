using WDMS.Application.Common;
using WDMS.Application.DTOs;
using WDMS.Domain.Enums;

namespace WDMS.Application.Interfaces;

public interface IProductService
{
    Task<Result<IReadOnlyList<ProductDto>>> GetAllAsync(string? search = null, CancellationToken ct = default);
    Task<Result<ProductDto>> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Result<ProductDto>> CreateAsync(ProductCreateUpdateDto dto, CancellationToken ct = default);
    Task<Result<ProductDto>> UpdateAsync(int id, ProductCreateUpdateDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
    Task<Result> RecordTransactionAsync(int productId, TransactionType type, decimal quantity, string? reference, string? notes, CancellationToken ct = default);
    Task<Result<IReadOnlyList<ProductDto>>> GetLowStockAsync(CancellationToken ct = default);
    Task<Result<ProductBatchDto>> AddBatchAsync(int productId, ProductBatchCreateDto dto, CancellationToken ct = default);
    Task<Result<IReadOnlyList<ProductBatchDto>>> GetBatchesAsync(int productId, CancellationToken ct = default);
}
