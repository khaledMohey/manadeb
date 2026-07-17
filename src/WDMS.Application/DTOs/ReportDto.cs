namespace WDMS.Application.DTOs;

public class ProfitLossReportDto
{
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    public decimal TotalSales { get; set; }
    public decimal TotalCost { get; set; }
    public decimal GrossProfit { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal NetProfit { get; set; }
    public decimal RepSales { get; set; }
    public decimal CustomerSales { get; set; }
}

public class InventoryMovementReportDto
{
    public DateTime Date { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal Before { get; set; }
    public decimal After { get; set; }
    public string? Reference { get; set; }
}

public class SalesReportDto
{
    public DateTime Date { get; set; }
    public string Source { get; set; } = string.Empty;
    public string CustomerOrRep { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string? Reference { get; set; }
}

public class ChartPointDto
{
    public string Label { get; set; } = string.Empty;
    public decimal Value { get; set; }
}

public class ReportsChartDto
{
    public List<ChartPointDto> SalesByDay { get; set; } = [];
    public List<ChartPointDto> SalesBySource { get; set; } = [];
    public List<ChartPointDto> ProfitBreakdown { get; set; } = [];
}

public class RepSettlementReportDto
{
    public int DeliveryId { get; set; }
    public string DeliveryNumber { get; set; } = string.Empty;
    public string RepresentativeName { get; set; } = string.Empty;
    public DateTime DeliveryDate { get; set; }
    public DateTime? SettlementDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal TotalDelivered { get; set; }
    public decimal SoldValue { get; set; }
    public decimal ReturnedValue { get; set; }
    public decimal CollectedAmount { get; set; }
    public decimal ShortageOrSurplus { get; set; }
    public decimal RemainingOnRep { get; set; }
    public List<RepSettlementLineDto> Lines { get; set; } = [];
}

public class RepSettlementLineDto
{
    public string ProductName { get; set; } = string.Empty;
    public decimal DeliveredQty { get; set; }
    public decimal ReturnedQty { get; set; }
    public decimal SoldQty { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}

public class ExpenseCreateDto
{
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime? ExpenseDate { get; set; }
    public string? Category { get; set; }
}
