using Microsoft.AspNetCore.Mvc;
using WDMS.Application.Common;

namespace WDMS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class ApiControllerBase : ControllerBase
{
    protected IActionResult FromResult(Result result)
    {
        if (result.Success) return Ok(new { success = true });
        return BadRequest(new { success = false, error = result.Error });
    }

    protected IActionResult FromResult<T>(Result<T> result)
    {
        if (result.Success) return Ok(new { success = true, data = result.Data });
        return BadRequest(new { success = false, error = result.Error });
    }
}
