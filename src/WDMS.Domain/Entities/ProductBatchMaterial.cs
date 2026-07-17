using WDMS.Domain.Common;

namespace WDMS.Domain.Entities;

public class ProductBatchMaterial : BaseEntity
{
    public int ProductBatchId { get; set; }
    public ProductBatch ProductBatch { get; set; } = null!;
    public int RawMaterialId { get; set; }
    public RawMaterial RawMaterial { get; set; } = null!;
    public decimal Quantity { get; set; }
}
