using WDMS.Domain.Common;

namespace WDMS.Domain.Entities;

public class ProductBatch : BaseEntity
{
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public string BatchNumber { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal RemainingQuantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal SalePrice { get; set; }
    public DateTime ProductionDate { get; set; } = DateTime.Now;
    public string? Notes { get; set; }

    public ICollection<ProductBatchMaterial> Materials { get; set; } = [];
}
