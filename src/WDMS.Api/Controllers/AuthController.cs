using Microsoft.AspNetCore.Mvc;
using WDMS.Application.DTOs;
using WDMS.Application.Interfaces;

namespace WDMS.Api.Controllers;

public class AuthController : ApiControllerBase
{
    private readonly IAuthService _service;
    public AuthController(IAuthService service) => _service = service;

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto dto, CancellationToken ct)
        => FromResult(await _service.LoginAsync(dto, ct));

    [HttpGet("me")]
    public async Task<IActionResult> Me(CancellationToken ct)
    {
        var token = GetToken();
        if (string.IsNullOrWhiteSpace(token)) return Unauthorized(new { success = false, error = "غير مسجل الدخول" });
        return FromResult(await _service.GetMeAsync(token, ct));
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        var token = GetToken();
        if (!string.IsNullOrWhiteSpace(token))
            await _service.LogoutAsync(token, ct);
        return Ok(new { success = true });
    }

    [HttpPost("rep-user")]
    public async Task<IActionResult> CreateRepUser([FromBody] CreateRepUserDto dto, CancellationToken ct)
        => FromResult(await _service.CreateOrUpdateRepUserAsync(dto, ct));

    private string? GetToken()
    {
        var header = Request.Headers.Authorization.FirstOrDefault();
        if (string.IsNullOrWhiteSpace(header)) return null;
        return header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
            ? header["Bearer ".Length..].Trim()
            : header.Trim();
    }
}
