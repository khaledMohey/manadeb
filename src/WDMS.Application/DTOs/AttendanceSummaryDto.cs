namespace WDMS.Application.DTOs;

public class AttendanceSummaryDto
{
    public int RepresentativeId { get; set; }
    public string RepresentativeName { get; set; } = string.Empty;
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal TotalHours { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal UnpaidHours { get; set; }
    public decimal UnpaidAmount { get; set; }
    public int WorkDays { get; set; }
    public bool IsPaid { get; set; }
    public DateTime? PaidDate { get; set; }
}
