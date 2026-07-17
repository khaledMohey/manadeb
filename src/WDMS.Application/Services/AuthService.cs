using WDMS.Application.Common;
using WDMS.Application.DTOs;
using WDMS.Application.Interfaces;
using WDMS.Domain.Entities;
using WDMS.Domain.Enums;

namespace WDMS.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _uow;

    public AuthService(IUnitOfWork uow) => _uow = uow;

    public async Task<Result<LoginResponseDto>> LoginAsync(LoginRequestDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
            return Result<LoginResponseDto>.Fail("اسم المستخدم وكلمة المرور مطلوبان");

        var users = await _uow.AppUsers.FindAsync(u => u.Username == dto.Username.Trim(), ct);
        var user = users.FirstOrDefault();
        if (user == null || !user.IsActive || !PasswordHasher.Verify(dto.Password, user.PasswordHash))
            return Result<LoginResponseDto>.Fail("بيانات الدخول غير صحيحة");

        var token = Guid.NewGuid().ToString("N");
        var expires = DateTime.UtcNow.AddDays(7);
        await _uow.AppSessions.AddAsync(new AppSession
        {
            UserId = user.Id,
            Token = token,
            ExpiresAt = expires
        }, ct);
        await _uow.SaveChangesAsync(ct);

        return Result<LoginResponseDto>.Ok(new LoginResponseDto
        {
            Token = token,
            Username = user.Username,
            DisplayName = user.DisplayName,
            Role = user.Role.ToString(),
            RepresentativeId = user.RepresentativeId,
            ExpiresAt = expires
        });
    }

    public async Task<Result<LoginResponseDto>> GetMeAsync(string token, CancellationToken ct = default)
    {
        var session = (await _uow.AppSessions.FindAsync(s => s.Token == token, ct)).FirstOrDefault();
        if (session == null || session.ExpiresAt < DateTime.UtcNow)
            return Result<LoginResponseDto>.Fail("الجلسة غير صالحة");

        var user = await _uow.AppUsers.GetByIdAsync(session.UserId, ct);
        if (user == null || !user.IsActive)
            return Result<LoginResponseDto>.Fail("المستخدم غير موجود");

        return Result<LoginResponseDto>.Ok(new LoginResponseDto
        {
            Token = token,
            Username = user.Username,
            DisplayName = user.DisplayName,
            Role = user.Role.ToString(),
            RepresentativeId = user.RepresentativeId,
            ExpiresAt = session.ExpiresAt
        });
    }

    public async Task<Result> LogoutAsync(string token, CancellationToken ct = default)
    {
        var sessions = await _uow.AppSessions.ListTrackedAsync(s => s.Token == token, ct);
        foreach (var s in sessions)
            await _uow.AppSessions.DeleteAsync(s.Id, ct);
        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }

    public async Task<Result> CreateOrUpdateRepUserAsync(CreateRepUserDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
            return Result.Fail("اسم المستخدم وكلمة المرور مطلوبان");

        var rep = await _uow.Representatives.GetByIdAsync(dto.RepresentativeId, ct);
        if (rep == null) return Result.Fail("المندوب غير موجود");

        var existingByUser = (await _uow.AppUsers.FindAsync(u => u.Username == dto.Username.Trim(), ct)).FirstOrDefault();
        var existingByRep = (await _uow.AppUsers.FindAsync(u => u.RepresentativeId == dto.RepresentativeId, ct)).FirstOrDefault();

        if (existingByUser != null && existingByRep?.Id != existingByUser.Id)
            return Result.Fail("اسم المستخدم مستخدم مسبقاً");

        if (existingByRep != null)
        {
            var tracked = await _uow.AppUsers.GetByIdAsync(existingByRep.Id, ct);
            tracked!.Username = dto.Username.Trim();
            tracked.PasswordHash = PasswordHasher.Hash(dto.Password);
            tracked.DisplayName = rep.Name;
            tracked.IsActive = true;
            tracked.Role = UserRole.Representative;
            await _uow.AppUsers.UpdateAsync(tracked, ct);
        }
        else
        {
            await _uow.AppUsers.AddAsync(new AppUser
            {
                Username = dto.Username.Trim(),
                PasswordHash = PasswordHasher.Hash(dto.Password),
                DisplayName = rep.Name,
                Role = UserRole.Representative,
                RepresentativeId = dto.RepresentativeId,
                IsActive = true
            }, ct);
        }

        await _uow.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
