using WDMS.Application.Common;
using WDMS.Application.DTOs;

namespace WDMS.Application.Interfaces;

public interface IAttendanceService
{
    Task<Result<AttendanceDto>> CheckInAsync(int representativeId, CancellationToken ct = default);
    Task<Result<AttendanceDto>> CheckOutAsync(int representativeId, CancellationToken ct = default);
    Task<Result<AttendanceDto?>> GetTodayAsync(int representativeId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<AttendanceDto>>> GetByRepresentativeAsync(int repId, DateTime from, DateTime to, CancellationToken ct = default);
    Task<Result<AttendanceSummaryDto>> GetSummaryAsync(int repId, int year, int month, CancellationToken ct = default);
    Task<Result<AttendanceSummaryDto>> MarkMonthPaidAsync(int repId, int year, int month, CancellationToken ct = default);
    Task<Result<decimal>> CalculateMonthlySalaryAsync(int repId, int year, int month, CancellationToken ct = default);
}
