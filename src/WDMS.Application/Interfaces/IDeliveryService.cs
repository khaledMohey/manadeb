using WDMS.Application.Common;
using WDMS.Application.DTOs;

namespace WDMS.Application.Interfaces;

public interface IDeliveryService
{
    Task<Result<DeliveryDto>> CreateDeliveryAsync(int representativeId, List<DeliveryItemDto> items, string? notes, CancellationToken ct = default);
    Task<Result<IReadOnlyList<DeliveryDto>>> GetDeliveriesAsync(int? repId = null, CancellationToken ct = default);
    Task<Result<ReturnResultDto>> SettleReturnAsync(ReturnSettlementDto dto, CancellationToken ct = default);
    Task<Result<IReadOnlyList<RepresentativeSummaryDto>>> GetRepresentativeSummariesAsync(CancellationToken ct = default);
}

public class ReturnResultDto
{
    public decimal SoldValue { get; set; }
    public decimal ReturnedValue { get; set; }
    public decimal CollectedAmount { get; set; }
    public decimal ShortageOrSurplus { get; set; }
    public decimal RemainingOnRepresentative { get; set; }
}
