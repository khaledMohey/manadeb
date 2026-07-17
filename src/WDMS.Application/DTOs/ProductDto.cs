namespace WDMS.Application.DTOs;

public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public decimal CurrentQuantity { get; set; }
    public decimal SalePrice { get; set; }
    public decimal PurchasePrice { get; set; }
    public string Unit { get; set; } = "قطعة";
    public decimal MinimumStock { get; set; }
    public bool IsLowStock { get; set; }
    public string? Notes { get; set; }
    /// <summary>قيمة البيع للمخزون الحالي محسوبة من الدفعات المتبقية.</summary>
    public decimal InventorySaleValue { get; set; }
    /// <summary>قيمة التكلفة للمخزون الحالي محسوبة من الدفعات المتبقية.</summary>
    public decimal InventoryCostValue { get; set; }
}

public class ProductCreateUpdateDto
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public decimal CurrentQuantity { get; set; }
    public decimal SalePrice { get; set; }
    public decimal PurchasePrice { get; set; }
    public string Unit { get; set; } = "قطعة";
    public decimal MinimumStock { get; set; }
    public string? Notes { get; set; }
}
