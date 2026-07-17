using WDMS.Domain.Common;

namespace WDMS.Domain.Entities;

public class Expense : BaseEntity
{
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime ExpenseDate { get; set; } = DateTime.Now;
    public int? AccountId { get; set; }
    public Account? Account { get; set; }
    public string? Category { get; set; }
    public string? Notes { get; set; }
}
