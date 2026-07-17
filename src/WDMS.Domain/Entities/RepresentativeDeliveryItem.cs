using WDMS.Domain.Common;

namespace WDMS.Domain.Entities;

public class RepresentativeDeliveryItem : BaseEntity
{
    public int DeliveryId { get; set; }
    public RepresentativeDelivery Delivery { get; set; } = null!;
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice => Quantity * UnitPrice;
}
