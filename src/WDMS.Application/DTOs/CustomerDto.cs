using WDMS.Domain.Enums;

namespace WDMS.Application.DTOs;

public class CustomerDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public decimal Balance { get; set; }
    public decimal CreditLimit { get; set; }
    public bool IsActive { get; set; }
    public string? Notes { get; set; }
}

public class CustomerStatementLineDto
{
    public DateTime Date { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Reference { get; set; } = string.Empty;
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
    public decimal Balance { get; set; }
}

public class InvoiceCreateDto
{
    public int CustomerId { get; set; }
    public int? RepresentativeId { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public decimal Discount { get; set; }
    public decimal PaidAmount { get; set; }
    public List<InvoiceLineDto> Items { get; set; } = [];
    public string? Notes { get; set; }
}

public class InvoiceLineDto
{
    public int ProductId { get; set; }
    public int? RepresentativeStockId { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public class PaymentCreateDto
{
    public int CustomerId { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public bool IsDirectToWarehouse { get; set; }
    public string? Reference { get; set; }
    public string? Notes { get; set; }
}
