using WDMS.Domain.Common;

namespace WDMS.Domain.Entities;

public class Customer : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public decimal Balance { get; set; }
    public decimal CreditLimit { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }

    public ICollection<CustomerPayment> Payments { get; set; } = [];
    public ICollection<Invoice> Invoices { get; set; } = [];
}
