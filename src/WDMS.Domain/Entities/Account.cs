using WDMS.Domain.Common;

namespace WDMS.Domain.Entities;

public class Account : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Type { get; set; } = "Asset";
    public decimal Balance { get; set; }
    public string? Description { get; set; }

    public ICollection<Expense> Expenses { get; set; } = [];
}
