using WDMS.Domain.Common;
using WDMS.Domain.Enums;

namespace WDMS.Domain.Entities;

public class CustomerPayment : BaseEntity
{
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public DateTime PaymentDate { get; set; } = DateTime.Now;
    public string? Reference { get; set; }
    public string? Notes { get; set; }
    public bool IsDirectToWarehouse { get; set; }
}
