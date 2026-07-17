using WDMS.Domain.Common;

namespace WDMS.Domain.Entities;

public class Attendance : BaseEntity
{
    public int RepresentativeId { get; set; }
    public Representative Representative { get; set; } = null!;
    public DateTime WorkDate { get; set; }
    public DateTime? CheckIn { get; set; }
    public DateTime? CheckOut { get; set; }
    public decimal WorkHours { get; set; }
    public decimal HourlyRate { get; set; }
    public decimal DailyEarnings => WorkHours * HourlyRate;
    public string? Notes { get; set; }
}
