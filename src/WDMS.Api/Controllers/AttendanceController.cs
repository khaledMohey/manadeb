using Microsoft.AspNetCore.Mvc;
using WDMS.Application.Interfaces;

namespace WDMS.Api.Controllers;

public class AttendanceController : ApiControllerBase
{
    private readonly IAttendanceService _service;
    public AttendanceController(IAttendanceService service) => _service = service;

    [HttpGet("{repId:int}/today")]
    public async Task<IActionResult> GetToday(int repId, CancellationToken ct)
        => FromResult(await _service.GetTodayAsync(repId, ct));

    [HttpGet("{repId:int}/summary")]
    public async Task<IActionResult> GetSummary(int repId, [FromQuery] int year, [FromQuery] int month, CancellationToken ct)
    {
        if (year < 2000 || month is < 1 or > 12)
            return BadRequest(new { success = false, error = "السنة أو الشهر غير صحيح" });
        return FromResult(await _service.GetSummaryAsync(repId, year, month, ct));
    }

    [HttpPost("{repId:int}/check-in")]
    public async Task<IActionResult> CheckIn(int repId, CancellationToken ct)
        => FromResult(await _service.CheckInAsync(repId, ct));

    [HttpPost("{repId:int}/check-out")]
    public async Task<IActionResult> CheckOut(int repId, CancellationToken ct)
        => FromResult(await _service.CheckOutAsync(repId, ct));

    [HttpPost("{repId:int}/mark-paid")]
    public async Task<IActionResult> MarkPaid(int repId, [FromQuery] int year, [FromQuery] int month, CancellationToken ct)
    {
        if (year < 2000 || month is < 1 or > 12)
            return BadRequest(new { success = false, error = "السنة أو الشهر غير صحيح" });
        return FromResult(await _service.MarkMonthPaidAsync(repId, year, month, ct));
    }

    [HttpGet("{repId:int}")]
    public async Task<IActionResult> GetRecords(int repId, [FromQuery] int year, [FromQuery] int month, CancellationToken ct)
    {
        if (year < 2000 || month is < 1 or > 12)
            return BadRequest(new { success = false, error = "السنة أو الشهر غير صحيح" });
        var from = new DateTime(year, month, 1);
        var to = from.AddMonths(1).AddDays(-1);
        return FromResult(await _service.GetByRepresentativeAsync(repId, from, to, ct));
    }

    [HttpGet("{repId:int}/salary")]
    public async Task<IActionResult> MonthlySalary(int repId, [FromQuery] int year, [FromQuery] int month, CancellationToken ct)
    {
        if (year < 2000 || month is < 1 or > 12)
            return BadRequest(new { success = false, error = "السنة أو الشهر غير صحيح" });
        return FromResult(await _service.CalculateMonthlySalaryAsync(repId, year, month, ct));
    }
}
