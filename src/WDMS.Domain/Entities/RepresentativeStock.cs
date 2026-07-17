using WDMS.Domain.Common;

namespace WDMS.Domain.Entities;

public class RepresentativeStock : BaseEntity
{
    public int RepresentativeId { get; set; }
    public Representative Representative { get; set; } = null!;
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int? ProductBatchId { get; set; }
    public ProductBatch? ProductBatch { get; set; }
    public string? BatchNumber { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal SalePrice { get; set; }
}
