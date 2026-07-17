using Microsoft.AspNetCore.Mvc;
using WDMS.Application.DTOs;
using WDMS.Application.Interfaces;

namespace WDMS.Api.Controllers;

public class InvoicesController : ApiControllerBase
{
    private readonly ICustomerService _service;
    public InvoicesController(ICustomerService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? representativeId, CancellationToken ct)
        => FromResult(await _service.GetInvoicesAsync(representativeId, ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
        => FromResult(await _service.GetInvoiceByIdAsync(id, ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] InvoiceCreateDto dto, CancellationToken ct)
        => FromResult(await _service.CreateInvoiceAsync(dto, ct));

    [HttpGet("{id:int}/export")]
    public async Task<IActionResult> Export(int id, [FromQuery] string format = "pdf", CancellationToken ct = default)
    {
        var result = await _service.ExportInvoiceAsync(id, format, ct);
        if (!result.Success) return BadRequest(new { success = false, error = result.Error });
        var isExcel = format.Equals("excel", StringComparison.OrdinalIgnoreCase)
            || format.Equals("xlsx", StringComparison.OrdinalIgnoreCase);
        var contentType = isExcel
            ? "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
            : "application/pdf";
        var fileName = isExcel ? $"invoice-{id}.xlsx" : $"invoice-{id}.pdf";
        return File(result.Data!, contentType, fileName);
    }
}
