namespace WDMS.Application.DTOs;

public class AttendanceDto
{
    public int Id { get; set; }
    public int RepresentativeId { get; set; }
    public string RepresentativeName { get; set; } = string.Empty;
    public DateTime WorkDate { get; set; }
    public DateTime? CheckIn { get; set; }
    public DateTime? CheckOut { get; set; }
    public decimal WorkHours { get; set; }
    public decimal HourlyRate { get; set; }
    public decimal DailyEarnings { get; set; }
}
