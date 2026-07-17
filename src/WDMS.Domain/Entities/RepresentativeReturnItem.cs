using WDMS.Domain.Common;

namespace WDMS.Domain.Entities;

public class RepresentativeReturnItem : BaseEntity
{
    public int ReturnId { get; set; }
    public RepresentativeReturn Return { get; set; } = null!;
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public decimal DeliveredQuantity { get; set; }
    public decimal ReturnedQuantity { get; set; }
    public decimal SoldQuantity => DeliveredQuantity - ReturnedQuantity;
    public decimal UnitPrice { get; set; }
}
