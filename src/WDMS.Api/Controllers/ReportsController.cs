using Microsoft.AspNetCore.Mvc;
using WDMS.Application.DTOs;
using WDMS.Application.Interfaces;

namespace WDMS.Api.Controllers;

public class ReportsController : ApiControllerBase
{
    private readonly IReportService _service;
    public ReportsController(IReportService service) => _service = service;

    [HttpGet("profit-loss")]
    public async Task<IActionResult> ProfitLoss([FromQuery] DateTime from, [FromQuery] DateTime to, CancellationToken ct)
        => FromResult(await _service.GetProfitLossAsync(from, to, ct));

    [HttpGet("inventory")]
    public async Task<IActionResult> Inventory([FromQuery] DateTime from, [FromQuery] DateTime to, CancellationToken ct)
        => FromResult(await _service.GetInventoryMovementsAsync(from, to, ct));

    [HttpGet("sales")]
    public async Task<IActionResult> Sales([FromQuery] DateTime from, [FromQuery] DateTime to, CancellationToken ct)
        => FromResult(await _service.GetSalesReportAsync(from, to, ct));

    [HttpGet("charts")]
    public async Task<IActionResult> Charts([FromQuery] DateTime from, [FromQuery] DateTime to, CancellationToken ct)
        => FromResult(await _service.GetChartsAsync(from, to, ct));

    [HttpGet("rep-settlements")]
    public async Task<IActionResult> RepSettlements([FromQuery] DateTime from, [FromQuery] DateTime to, CancellationToken ct)
        => FromResult(await _service.GetRepresentativeSettlementsAsync(from, to, ct));

    [HttpPost("expenses")]
    public async Task<IActionResult> AddExpense([FromBody] ExpenseCreateDto dto, CancellationToken ct)
        => FromResult(await _service.AddExpenseAsync(dto, ct));
}
