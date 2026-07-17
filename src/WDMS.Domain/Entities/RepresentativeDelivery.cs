using WDMS.Domain.Common;
using WDMS.Domain.Enums;

namespace WDMS.Domain.Entities;

public class RepresentativeDelivery : BaseEntity
{
    public int RepresentativeId { get; set; }
    public Representative Representative { get; set; } = null!;
    public string DeliveryNumber { get; set; } = string.Empty;
    public DateTime DeliveryDate { get; set; } = DateTime.Now;
    public decimal TotalValue { get; set; }
    public decimal CollectedAmount { get; set; }
    public DeliveryStatus Status { get; set; } = DeliveryStatus.Open;
    public string? Notes { get; set; }

    public ICollection<RepresentativeDeliveryItem> Items { get; set; } = [];
    public RepresentativeReturn? Return { get; set; }
}
