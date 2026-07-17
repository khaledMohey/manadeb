using WDMS.Domain.Common;

namespace WDMS.Domain.Entities;

public class Salary : BaseEntity
{
    public int RepresentativeId { get; set; }
    public Representative Representative { get; set; } = null!;
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal TotalHours { get; set; }
    public decimal TotalAmount { get; set; }
    public bool IsPaid { get; set; }
    public DateTime? PaidDate { get; set; }
    public string? Notes { get; set; }
}
