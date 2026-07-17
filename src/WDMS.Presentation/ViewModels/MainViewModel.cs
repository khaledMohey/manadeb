using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WDMS.Presentation.Views;

namespace WDMS.Presentation.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly IServiceProvider _services;

    [ObservableProperty] private object? _currentView;
    [ObservableProperty] private string _currentTitle = "لوحة التحكم";

    public MainViewModel(
        IServiceProvider services,
        DashboardViewModel dashboard)
    {
        _services = services;
        CurrentView = dashboard;
    }

    [RelayCommand] private void NavigateDashboard() => Navigate<DashboardViewModel>("لوحة التحكم");
    [RelayCommand] private void NavigateProducts() => Navigate<ProductsViewModel>("المنتجات والمخزن");
    [RelayCommand] private void NavigateInventory() => Navigate<InventoryViewModel>("حركة المخزن");
    [RelayCommand] private void NavigateRepresentatives() => Navigate<RepresentativesViewModel>("المندوبين");
    [RelayCommand] private void NavigateDeliveries() => Navigate<DeliveriesViewModel>("تسليم البضاعة");
    [RelayCommand] private void NavigateReturns() => Navigate<ReturnsViewModel>("مرتجعات المندوبين");
    [RelayCommand] private void NavigateRepSummary() => Navigate<RepSummaryViewModel>("كشف المندوبين");
    [RelayCommand] private void NavigateCustomers() => Navigate<CustomersViewModel>("العملاء");
    [RelayCommand] private void NavigateInvoices() => Navigate<InvoicesViewModel>("الفواتير");
    [RelayCommand] private void NavigateAttendance() => Navigate<AttendanceViewModel>("الحضور والانصراف");
    [RelayCommand] private void NavigateReports() => Navigate<ReportsViewModel>("التقارير");

    private void Navigate<TViewModel>(string title) where TViewModel : ViewModelBase
    {
        CurrentTitle = title;
        CurrentView = _services.GetService(typeof(TViewModel));
    }
}
