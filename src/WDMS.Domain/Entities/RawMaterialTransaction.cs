using WDMS.Domain.Common;
using WDMS.Domain.Enums;

namespace WDMS.Domain.Entities;

public class RawMaterialTransaction : BaseEntity
{
    public int RawMaterialId { get; set; }
    public RawMaterial RawMaterial { get; set; } = null!;
    public TransactionType Type { get; set; }
    public decimal Quantity { get; set; }
    public decimal QuantityBefore { get; set; }
    public decimal QuantityAfter { get; set; }
    public string? Reference { get; set; }
    public string? Notes { get; set; }
    public DateTime TransactionDate { get; set; } = DateTime.Now;
}
