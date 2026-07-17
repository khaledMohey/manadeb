using WDMS.Domain.Common;

namespace WDMS.Domain.Entities;

public class AppSession : BaseEntity
{
    public int UserId { get; set; }
    public AppUser User { get; set; } = null!;
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}
