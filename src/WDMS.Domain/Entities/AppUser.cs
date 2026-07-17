using WDMS.Domain.Common;
using WDMS.Domain.Enums;

namespace WDMS.Domain.Entities;

public class AppUser : BaseEntity
{
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Admin;
    public int? RepresentativeId { get; set; }
    public Representative? Representative { get; set; }
    public bool IsActive { get; set; } = true;
}
