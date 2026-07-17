using WDMS.Application.Common;
using WDMS.Application.DTOs;

namespace WDMS.Application.Interfaces;

public interface IAuthService
{
    Task<Result<LoginResponseDto>> LoginAsync(LoginRequestDto dto, CancellationToken ct = default);
    Task<Result<LoginResponseDto>> GetMeAsync(string token, CancellationToken ct = default);
    Task<Result> LogoutAsync(string token, CancellationToken ct = default);
    Task<Result> CreateOrUpdateRepUserAsync(CreateRepUserDto dto, CancellationToken ct = default);
}
