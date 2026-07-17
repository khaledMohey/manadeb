using Microsoft.AspNetCore.Mvc;
using WDMS.Application.DTOs;
using WDMS.Application.Interfaces;
using WDMS.Domain.Enums;

namespace WDMS.Api.Controllers;

public class ProductsController : ApiControllerBase
{
    private readonly IProductService _service;
    public ProductsController(IProductService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search, CancellationToken ct)
        => FromResult(await _service.GetAllAsync(search, ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
        => FromResult(await _service.GetByIdAsync(id, ct));

    [HttpGet("low-stock")]
    public async Task<IActionResult> GetLowStock(CancellationToken ct)
        => FromResult(await _service.GetLowStockAsync(ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ProductCreateUpdateDto dto, CancellationToken ct)
        => FromResult(await _service.CreateAsync(dto, ct));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] ProductCreateUpdateDto dto, CancellationToken ct)
        => FromResult(await _service.UpdateAsync(id, dto, ct));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
        => FromResult(await _service.DeleteAsync(id, ct));

    [HttpPost("{id:int}/transaction")]
    public async Task<IActionResult> Transaction(int id, [FromBody] InventoryTransactionRequest req, CancellationToken ct)
        => FromResult(await _service.RecordTransactionAsync(id, req.Type, req.Quantity, req.Reference, req.Notes, ct));

    [HttpGet("{id:int}/batches")]
    public async Task<IActionResult> GetBatches(int id, CancellationToken ct)
        => FromResult(await _service.GetBatchesAsync(id, ct));

    [HttpPost("{id:int}/batches")]
    public async Task<IActionResult> AddBatch(int id, [FromBody] ProductBatchCreateDto dto, CancellationToken ct)
        => FromResult(await _service.AddBatchAsync(id, dto, ct));
}

public record InventoryTransactionRequest(TransactionType Type, decimal Quantity, string? Reference, string? Notes);
