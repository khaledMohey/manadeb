using WDMS.Domain.Common;

namespace WDMS.Domain.Entities;

public class RepresentativeReturn : BaseEntity
{
    public int DeliveryId { get; set; }
    public RepresentativeDelivery Delivery { get; set; } = null!;
    public DateTime ReturnDate { get; set; } = DateTime.Now;
    public decimal ReturnedValue { get; set; }
    public decimal SoldValue { get; set; }
    public decimal CollectedAmount { get; set; }
    public decimal ShortageOrSurplus { get; set; }
    public decimal RemainingOnRepresentative { get; set; }
    public string? Notes { get; set; }

    public ICollection<RepresentativeReturnItem> Items { get; set; } = [];
}
