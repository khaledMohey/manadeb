using WDMS.Domain.Common;

namespace WDMS.Domain.Entities;

public class RawMaterial : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public decimal CurrentQuantity { get; set; }
    public string Unit { get; set; } = "قطعة";
    public string? Notes { get; set; }

    public ICollection<RawMaterialTransaction> Transactions { get; set; } = [];
    public ICollection<ProductBatchMaterial> BatchMaterials { get; set; } = [];
}
