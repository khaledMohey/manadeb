using WDMS.Domain.Common;

namespace WDMS.Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public decimal CurrentQuantity { get; set; }
    public decimal SalePrice { get; set; }
    public decimal PurchasePrice { get; set; }
    public string Unit { get; set; } = "قطعة";
    public decimal MinimumStock { get; set; }
    public string? Notes { get; set; }

    public ICollection<InventoryTransaction> InventoryTransactions { get; set; } = [];
    public ICollection<ProductBatch> Batches { get; set; } = [];
    public ICollection<RepresentativeDeliveryItem> DeliveryItems { get; set; } = [];
    public ICollection<RepresentativeReturnItem> ReturnItems { get; set; } = [];
    public ICollection<InvoiceItem> InvoiceItems { get; set; } = [];

    public bool IsLowStock => CurrentQuantity <= MinimumStock;
}
