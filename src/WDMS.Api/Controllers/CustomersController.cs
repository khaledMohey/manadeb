using Microsoft.AspNetCore.Mvc;
using WDMS.Application.DTOs;
using WDMS.Application.Interfaces;

namespace WDMS.Api.Controllers;

public class CustomersController : ApiControllerBase
{
    private readonly ICustomerService _service;
    public CustomersController(ICustomerService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search, CancellationToken ct)
        => FromResult(await _service.GetAllAsync(search, ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CustomerDto dto, CancellationToken ct)
        => FromResult(await _service.CreateAsync(dto, ct));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] CustomerDto dto, CancellationToken ct)
        => FromResult(await _service.UpdateAsync(id, dto, ct));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
        => FromResult(await _service.DeleteAsync(id, ct));

    [HttpPost("payments")]
    public async Task<IActionResult> AddPayment([FromBody] PaymentCreateDto dto, CancellationToken ct)
        => FromResult(await _service.AddPaymentAsync(dto, ct));

    [HttpPost("invoices")]
    public async Task<IActionResult> CreateInvoice([FromBody] InvoiceCreateDto dto, CancellationToken ct)
        => FromResult(await _service.CreateInvoiceAsync(dto, ct));

    [HttpGet("{id:int}/statement")]
    public async Task<IActionResult> Statement(int id, [FromQuery] DateTime? from, [FromQuery] DateTime? to, CancellationToken ct)
        => FromResult(await _service.GetStatementAsync(id, from, to, ct));
}
