using Microsoft.AspNetCore.Mvc;
using WDMS.Application.DTOs;
using WDMS.Application.Interfaces;

namespace WDMS.Api.Controllers;

public class RawMaterialsController : ApiControllerBase
{
    private readonly IRawMaterialService _service;
    public RawMaterialsController(IRawMaterialService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search, CancellationToken ct)
        => FromResult(await _service.GetAllAsync(search, ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
        => FromResult(await _service.GetByIdAsync(id, ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] RawMaterialCreateUpdateDto dto, CancellationToken ct)
        => FromResult(await _service.CreateAsync(dto, ct));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] RawMaterialCreateUpdateDto dto, CancellationToken ct)
        => FromResult(await _service.UpdateAsync(id, dto, ct));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
        => FromResult(await _service.DeleteAsync(id, ct));

    [HttpPost("{id:int}/add-quantity")]
    public async Task<IActionResult> AddQuantity(int id, [FromBody] RawMaterialQuantityDto dto, CancellationToken ct)
        => FromResult(await _service.AddQuantityAsync(id, dto, ct));

    [HttpPost("{id:int}/adjust-quantity")]
    public async Task<IActionResult> AdjustQuantity(int id, [FromBody] RawMaterialQuantityDto dto, CancellationToken ct)
        => FromResult(await _service.AdjustQuantityAsync(id, dto, ct));
}
