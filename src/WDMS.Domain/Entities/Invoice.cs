using WDMS.Domain.Common;
using WDMS.Domain.Enums;

namespace WDMS.Domain.Entities;

public class Invoice : BaseEntity
{
    public string InvoiceNumber { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public int? RepresentativeId { get; set; }
    public Representative? Representative { get; set; }
    public DateTime InvoiceDate { get; set; } = DateTime.Now;
    public decimal SubTotal { get; set; }
    public decimal Discount { get; set; }
    public decimal Total { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal Remaining => Total - PaidAmount;
    public PaymentMethod PaymentMethod { get; set; }
    public InvoiceStatus Status { get; set; } = InvoiceStatus.Unpaid;
    public string? Notes { get; set; }

    public ICollection<InvoiceItem> Items { get; set; } = [];
}
