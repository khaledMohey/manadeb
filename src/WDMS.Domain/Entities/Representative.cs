using WDMS.Domain.Common;

namespace WDMS.Domain.Entities;

public class Representative : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public decimal HourlyRate { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }

    public ICollection<RepresentativeDelivery> Deliveries { get; set; } = [];
    public ICollection<Attendance> Attendances { get; set; } = [];
    public ICollection<RepresentativeStock> Stocks { get; set; } = [];
    public ICollection<Invoice> Invoices { get; set; } = [];
}
