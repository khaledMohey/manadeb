using Microsoft.AspNetCore.Mvc;
using WDMS.Application.DTOs;
using WDMS.Application.Interfaces;

namespace WDMS.Api.Controllers;

public class RepresentativesController : ApiControllerBase
{
    private readonly IRepresentativeService _service;
    public RepresentativesController(IRepresentativeService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => FromResult(await _service.GetAllAsync(ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] RepresentativeDto dto, CancellationToken ct)
        => FromResult(await _service.CreateAsync(dto, ct));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] RepresentativeDto dto, CancellationToken ct)
        => FromResult(await _service.UpdateAsync(id, dto, ct));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
        => FromResult(await _service.DeleteAsync(id, ct));

    [HttpGet("{id:int}/stock")]
    public async Task<IActionResult> Stock(int id, CancellationToken ct)
        => FromResult(await _service.GetStockAsync(id, ct));
}
