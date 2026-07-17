namespace WDMS.Application.DTOs;

public class RawMaterialDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public decimal CurrentQuantity { get; set; }
    public string Unit { get; set; } = "قطعة";
    public string? Notes { get; set; }
}

public class RawMaterialCreateUpdateDto
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public decimal CurrentQuantity { get; set; }
    public string Unit { get; set; } = "قطعة";
    public string? Notes { get; set; }
}

public class RawMaterialQuantityDto
{
    public decimal Quantity { get; set; }
    public string? Reference { get; set; }
    public string? Notes { get; set; }
}

public class ProductBatchMaterialDto
{
    public int RawMaterialId { get; set; }
    public string RawMaterialName { get; set; } = string.Empty;
    public string RawMaterialUnit { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
}

public class ProductBatchMaterialInputDto
{
    public int RawMaterialId { get; set; }
    public decimal Quantity { get; set; }
}

public class ProductBatchDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string BatchNumber { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal RemainingQuantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal SalePrice { get; set; }
    public DateTime ProductionDate { get; set; }
    public string? Notes { get; set; }
    public List<ProductBatchMaterialDto> Materials { get; set; } = [];
}

public class ProductBatchCreateDto
{
    public decimal Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal SalePrice { get; set; }
    public DateTime? ProductionDate { get; set; }
    public string? Notes { get; set; }
    public bool ConsumeRawMaterials { get; set; }
    public List<ProductBatchMaterialInputDto> Materials { get; set; } = [];
}
