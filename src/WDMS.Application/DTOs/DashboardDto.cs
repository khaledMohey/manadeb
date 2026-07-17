namespace WDMS.Application.DTOs;

public class DashboardDto
{
    public decimal TotalSalesToday { get; set; }
    public decimal TotalCollectionsToday { get; set; }
    public decimal TotalProfitToday { get; set; }
    public int ActiveRepresentatives { get; set; }
    public int LowStockProductsCount { get; set; }
    public int OpenDeliveriesCount { get; set; }
    public decimal TotalCustomerDebt { get; set; }
    public List<ProductDto> LowStockProducts { get; set; } = [];
}
