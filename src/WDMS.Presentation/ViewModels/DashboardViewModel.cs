using CommunityToolkit.Mvvm.Input;
using WDMS.Application.DTOs;
using WDMS.Application.Interfaces;

namespace WDMS.Presentation.ViewModels;

public partial class DashboardViewModel : ViewModelBase
{
    private readonly IDashboardService _dashboard;

    public decimal TotalSalesToday { get; set; }
    public decimal TotalCollectionsToday { get; set; }
    public decimal TotalProfitToday { get; set; }
    public int ActiveRepresentatives { get; set; }
    public int LowStockProductsCount { get; set; }
    public int OpenDeliveriesCount { get; set; }
    public decimal TotalCustomerDebt { get; set; }
    public List<ProductDto> LowStockProducts { get; set; } = [];

    public DashboardViewModel(IDashboardService dashboard)
    {
        _dashboard = dashboard;
        _ = LoadAsync();
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        IsBusy = true;
        ClearMessages();
        var result = await _dashboard.GetDashboardAsync();
        if (result.Success && result.Data != null)
        {
            var d = result.Data;
            TotalSalesToday = d.TotalSalesToday;
            TotalCollectionsToday = d.TotalCollectionsToday;
            TotalProfitToday = d.TotalProfitToday;
            ActiveRepresentatives = d.ActiveRepresentatives;
            LowStockProductsCount = d.LowStockProductsCount;
            OpenDeliveriesCount = d.OpenDeliveriesCount;
            TotalCustomerDebt = d.TotalCustomerDebt;
            LowStockProducts = d.LowStockProducts.ToList();
            OnPropertyChanged(nameof(TotalSalesToday));
            OnPropertyChanged(nameof(TotalCollectionsToday));
            OnPropertyChanged(nameof(TotalProfitToday));
            OnPropertyChanged(nameof(ActiveRepresentatives));
            OnPropertyChanged(nameof(LowStockProductsCount));
            OnPropertyChanged(nameof(OpenDeliveriesCount));
            OnPropertyChanged(nameof(TotalCustomerDebt));
            OnPropertyChanged(nameof(LowStockProducts));
        }
        else ErrorMessage = result.Error;
        IsBusy = false;
    }
}
