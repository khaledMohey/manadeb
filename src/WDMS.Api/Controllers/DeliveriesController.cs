using Microsoft.AspNetCore.Mvc;
using WDMS.Application.DTOs;
using WDMS.Application.Interfaces;

namespace WDMS.Api.Controllers;

public class DeliveriesController : ApiControllerBase
{
    private readonly IDeliveryService _service;
    public DeliveriesController(IDeliveryService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? representativeId, CancellationToken ct)
        => FromResult(await _service.GetDeliveriesAsync(representativeId, ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDeliveryRequest req, CancellationToken ct)
        => FromResult(await _service.CreateDeliveryAsync(req.RepresentativeId, req.Items, req.Notes, ct));

    [HttpPost("settle-return")]
    public async Task<IActionResult> SettleReturn([FromBody] ReturnSettlementDto dto, CancellationToken ct)
        => FromResult(await _service.SettleReturnAsync(dto, ct));

    [HttpGet("summaries")]
    public async Task<IActionResult> Summaries(CancellationToken ct)
        => FromResult(await _service.GetRepresentativeSummariesAsync(ct));
}

public record CreateDeliveryRequest(int RepresentativeId, List<DeliveryItemDto> Items, string? Notes);
