using WDMS.Application.Common;
using WDMS.Application.DTOs;
using WDMS.Application.Interfaces;
using WDMS.Domain.Entities;

namespace WDMS.Application.Services;

public class AttendanceService : IAttendanceService
{
    private readonly IUnitOfWork _uow;

    public AttendanceService(IUnitOfWork uow) => _uow = uow;

    public async Task<Result<AttendanceDto>> CheckInAsync(int representativeId, CancellationToken ct = default)
    {
        var rep = await _uow.Representatives.GetByIdAsync(representativeId, ct);
        if (rep == null) return Result<AttendanceDto>.Fail("المندوب غير موجود");
        if (rep.HourlyRate <= 0) return Result<AttendanceDto>.Fail("حدد سعر الساعة للمندوب أولاً من شاشة المندوبين");

        var (todayStart, todayEnd) = GetTodayRange();
        var existing = await _uow.Attendances.FirstTrackedAsync(a =>
            a.RepresentativeId == representativeId
            && a.WorkDate >= todayStart
            && a.WorkDate < todayEnd, ct);

        if (existing?.CheckIn != null && existing.CheckOut == null)
            return Result<AttendanceDto>.Fail("المندوب مسجّل حضوره الآن — سجّل الانصراف عند المغادرة");

        if (existing?.CheckOut != null)
            return Result<AttendanceDto>.Fail("تم إغلاق يوم العمل — غداً سجّل حضوراً جديداً");

        if (existing == null)
        {
            existing = new Attendance
            {
                RepresentativeId = representativeId,
                WorkDate = todayStart,
                CheckIn = DateTime.Now,
                HourlyRate = rep.HourlyRate,
                WorkHours = 0
            };
            await _uow.Attendances.AddAsync(existing, ct);
        }
        else
        {
            existing.CheckIn = DateTime.Now;
            existing.CheckOut = null;
            existing.WorkHours = 0;
            existing.HourlyRate = rep.HourlyRate;
        }

        await _uow.SaveChangesAsync(ct);
        return Result<AttendanceDto>.Ok(Map(existing, rep.Name));
    }

    public async Task<Result<AttendanceDto>> CheckOutAsync(int representativeId, CancellationToken ct = default)
    {
        var rep = await _uow.Representatives.GetByIdAsync(representativeId, ct);
        if (rep == null) return Result<AttendanceDto>.Fail("المندوب غير موجود");

        var (todayStart, todayEnd) = GetTodayRange();
        var record = await _uow.Attendances.FirstTrackedAsync(a =>
            a.RepresentativeId == representativeId
            && a.WorkDate >= todayStart
            && a.WorkDate < todayEnd, ct);

        if (record?.CheckIn == null) return Result<AttendanceDto>.Fail("اضغط «تسجيل حضور» أولاً قبل الانصراف");
        if (record.CheckOut != null) return Result<AttendanceDto>.Fail("تم تسجيل الانصراف اليوم مسبقاً");

        record.CheckOut = DateTime.Now;
        record.WorkHours = Math.Round((decimal)(record.CheckOut.Value - record.CheckIn!.Value).TotalHours, 2);
        if (record.WorkHours < 0) record.WorkHours = 0;

        await _uow.SaveChangesAsync(ct);
        return Result<AttendanceDto>.Ok(Map(record, rep.Name));
    }

    public async Task<Result<AttendanceDto?>> GetTodayAsync(int representativeId, CancellationToken ct = default)
    {
        var rep = await _uow.Representatives.GetByIdAsync(representativeId, ct);
        if (rep == null) return Result<AttendanceDto?>.Fail("المندوب غير موجود");

        var (todayStart, todayEnd) = GetTodayRange();
        var record = await _uow.Attendances.FirstTrackedAsync(a =>
            a.RepresentativeId == representativeId
            && a.WorkDate >= todayStart
            && a.WorkDate < todayEnd, ct);

        return Result<AttendanceDto?>.Ok(record == null ? null : Map(record, rep.Name));
    }

    public async Task<Result<IReadOnlyList<AttendanceDto>>> GetByRepresentativeAsync(int repId, DateTime from, DateTime to, CancellationToken ct = default)
    {
        var range = DateRangeHelper.Normalize(from, to);
        var rep = await _uow.Representatives.GetByIdAsync(repId, ct);
        var list = await _uow.Attendances.FindAsync(a =>
            a.RepresentativeId == repId
            && a.WorkDate >= range.FromInclusive
            && a.WorkDate < range.ToExclusive, ct);

        return Result<IReadOnlyList<AttendanceDto>>.Ok(
            list.OrderByDescending(a => a.WorkDate)
                .Select(a => Map(a, rep?.Name ?? ""))
                .ToList());
    }

    public async Task<Result<AttendanceSummaryDto>> GetSummaryAsync(int repId, int year, int month, CancellationToken ct = default)
    {
        if (month is < 1 or > 12) return Result<AttendanceSummaryDto>.Fail("الشهر غير صحيح");
        var rep = await _uow.Representatives.GetByIdAsync(repId, ct);
        if (rep == null) return Result<AttendanceSummaryDto>.Fail("المندوب غير موجود");

        var from = new DateTime(year, month, 1);
        var to = from.AddMonths(1).AddDays(-1);
        var attendances = await GetByRepresentativeAsync(repId, from, to, ct);
        if (!attendances.Success) return Result<AttendanceSummaryDto>.Fail(attendances.Error!);

        var salary = await _uow.Salaries.FirstTrackedAsync(s =>
            s.RepresentativeId == repId && s.Year == year && s.Month == month, ct);

        return Result<AttendanceSummaryDto>.Ok(BuildSummary(rep.Name, repId, year, month, attendances.Data!, salary));
    }

    public async Task<Result<AttendanceSummaryDto>> MarkMonthPaidAsync(int repId, int year, int month, CancellationToken ct = default)
    {
        if (month is < 1 or > 12) return Result<AttendanceSummaryDto>.Fail("الشهر غير صحيح");
        var rep = await _uow.Representatives.GetByIdAsync(repId, ct);
        if (rep == null) return Result<AttendanceSummaryDto>.Fail("المندوب غير موجود");

        var summaryResult = await GetSummaryAsync(repId, year, month, ct);
        if (!summaryResult.Success) return summaryResult;
        if (summaryResult.Data!.UnpaidAmount <= 0)
            return Result<AttendanceSummaryDto>.Fail("لا يوجد مستحقات معلّقة للقبض");

        var from = new DateTime(year, month, 1);
        var to = from.AddMonths(1).AddDays(-1);
        var attendances = await GetByRepresentativeAsync(repId, from, to, ct);
        var completed = Completed(attendances.Data!);

        var salary = await _uow.Salaries.FirstTrackedAsync(s =>
            s.RepresentativeId == repId && s.Year == year && s.Month == month, ct);

        if (salary == null)
        {
            salary = new Salary
            {
                RepresentativeId = repId,
                Year = year,
                Month = month,
                TotalHours = completed.Sum(a => a.WorkHours),
                TotalAmount = completed.Sum(a => a.DailyEarnings)
            };
            await _uow.Salaries.AddAsync(salary, ct);
        }
        else
        {
            salary.TotalHours = completed.Sum(a => a.WorkHours);
            salary.TotalAmount = completed.Sum(a => a.DailyEarnings);
        }

        salary.IsPaid = true;
        salary.PaidDate = DateTime.Now;
        await _uow.SaveChangesAsync(ct);

        return Result<AttendanceSummaryDto>.Ok(BuildSummary(rep.Name, repId, year, month, attendances.Data!, salary));
    }

    public async Task<Result<decimal>> CalculateMonthlySalaryAsync(int repId, int year, int month, CancellationToken ct = default)
    {
        var summary = await GetSummaryAsync(repId, year, month, ct);
        if (!summary.Success) return Result<decimal>.Fail(summary.Error!);
        return Result<decimal>.Ok(summary.Data!.UnpaidAmount > 0 ? summary.Data.UnpaidAmount : summary.Data.TotalAmount);
    }

    private static AttendanceSummaryDto BuildSummary(
        string repName, int repId, int year, int month,
        IReadOnlyList<AttendanceDto> all, Salary? salary)
    {
        var completed = Completed(all);
        var totalHours = completed.Sum(a => a.WorkHours);
        var totalAmount = completed.Sum(a => a.DailyEarnings);
        var (unpaidHours, unpaidAmount) = CalcUnpaid(completed, salary);

        return new AttendanceSummaryDto
        {
            RepresentativeId = repId,
            RepresentativeName = repName,
            Year = year,
            Month = month,
            TotalHours = totalHours,
            TotalAmount = totalAmount,
            UnpaidHours = unpaidHours,
            UnpaidAmount = unpaidAmount,
            WorkDays = completed.Count,
            IsPaid = salary?.IsPaid ?? false,
            PaidDate = salary?.PaidDate
        };
    }

    private static List<AttendanceDto> Completed(IReadOnlyList<AttendanceDto> all)
        => all.Where(a => a.CheckIn != null && a.CheckOut != null).ToList();

    private static (decimal Hours, decimal Amount) CalcUnpaid(List<AttendanceDto> completed, Salary? salary)
    {
        if (salary?.IsPaid != true || salary.PaidDate == null)
            return (completed.Sum(a => a.WorkHours), completed.Sum(a => a.DailyEarnings));

        var paidAt = salary.PaidDate.Value;
        var pending = completed.Where(a => a.CheckOut > paidAt).ToList();
        return (pending.Sum(a => a.WorkHours), pending.Sum(a => a.DailyEarnings));
    }

    private static (DateTime Start, DateTime End) GetTodayRange()
    {
        var start = DateTime.Today;
        return (start, start.AddDays(1));
    }

    private static AttendanceDto Map(Attendance a, string repName) => new()
    {
        Id = a.Id,
        RepresentativeId = a.RepresentativeId,
        RepresentativeName = repName,
        WorkDate = a.WorkDate,
        CheckIn = a.CheckIn,
        CheckOut = a.CheckOut,
        WorkHours = a.WorkHours,
        HourlyRate = a.HourlyRate,
        DailyEarnings = Math.Round(a.WorkHours * a.HourlyRate, 2)
    };
}
