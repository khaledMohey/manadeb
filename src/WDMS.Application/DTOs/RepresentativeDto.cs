namespace WDMS.Application.DTOs;

public class RepresentativeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public decimal HourlyRate { get; set; }
    public bool IsActive { get; set; }
    public string? Username { get; set; }
    public string? Password { get; set; }
    public bool HasLogin { get; set; }
}

public class DeliveryDto
{
    public int Id { get; set; }
    public string DeliveryNumber { get; set; } = string.Empty;
    public int RepresentativeId { get; set; }
    public string RepresentativeName { get; set; } = string.Empty;
    public DateTime DeliveryDate { get; set; }
    public decimal TotalValue { get; set; }
    public decimal CollectedAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public List<DeliveryItemDto> Items { get; set; } = [];
}

public class DeliveryItemDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public string? BatchNumber { get; set; }
    public decimal? UnitCost { get; set; }
}

public class ReturnSettlementDto
{
    public int DeliveryId { get; set; }
    public List<ReturnItemInputDto> Items { get; set; } = [];
    public decimal CollectedAmount { get; set; }
    public string? Notes { get; set; }
}

public class ReturnItemInputDto
{
    public int ProductId { get; set; }
    public decimal ReturnedQuantity { get; set; }
}

public class RepresentativeSummaryDto
{
    public int RepresentativeId { get; set; }
    public string RepresentativeName { get; set; } = string.Empty;
    public decimal TotalDelivered { get; set; }
    public decimal TotalSold { get; set; }
    public decimal TotalReturned { get; set; }
    public decimal TotalCollected { get; set; }
    public decimal RemainingOnRep { get; set; }
}
