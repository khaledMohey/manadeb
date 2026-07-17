using Microsoft.AspNetCore.Mvc;
using WDMS.Application.Interfaces;

namespace WDMS.Api.Controllers;

public class DashboardController : ApiControllerBase
{
    private readonly IDashboardService _service;
    public DashboardController(IDashboardService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken ct)
        => FromResult(await _service.GetDashboardAsync(ct));
}
