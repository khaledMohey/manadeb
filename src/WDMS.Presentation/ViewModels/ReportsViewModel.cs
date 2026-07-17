using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using WDMS.Application.DTOs;
using WDMS.Application.Interfaces;

namespace WDMS.Presentation.ViewModels;

public partial class ReportsViewModel : ViewModelBase
{
    private readonly IReportService _reportService;

    [ObservableProperty] private DateTime _fromDate = DateTime.Today.AddMonths(-1);
    [ObservableProperty] private DateTime _toDate = DateTime.Today;
    [ObservableProperty] private ProfitLossReportDto? _profitLoss;
    [ObservableProperty] private List<InventoryMovementReportDto> _inventoryMovements = [];
    [ObservableProperty] private List<SalesReportDto> _sales = [];

    public ReportsViewModel(IReportService reportService) => _reportService = reportService;

    [RelayCommand] private async Task LoadProfitLossAsync()
    {
        var r = await _reportService.GetProfitLossAsync(FromDate, ToDate);
        if (r.Success) ProfitLoss = r.Data;
    }

    [RelayCommand] private async Task LoadInventoryAsync()
    {
        var r = await _reportService.GetInventoryMovementsAsync(FromDate, ToDate);
        if (r.Success) InventoryMovements = r.Data!.ToList();
    }

    [RelayCommand] private async Task LoadSalesAsync()
    {
        var r = await _reportService.GetSalesReportAsync(FromDate, ToDate);
        if (r.Success) Sales = r.Data!.ToList();
    }

    [RelayCommand] private async Task ExportSalesExcelAsync()
    {
        if (Sales.Count == 0) await LoadSalesAsync();
        var dlg = new SaveFileDialog { Filter = "Excel|*.xlsx", FileName = "SalesReport.xlsx" };
        if (dlg.ShowDialog() == true)
        {
            await _reportService.ExportToExcelAsync(Sales, dlg.FileName, "المبيعات");
            StatusMessage = "تم التصدير";
        }
    }

    [RelayCommand] private async Task ExportSalesPdfAsync()
    {
        if (Sales.Count == 0) await LoadSalesAsync();
        var dlg = new SaveFileDialog { Filter = "PDF|*.pdf", FileName = "SalesReport.pdf" };
        if (dlg.ShowDialog() == true)
        {
            var rows = new List<string[]> { new[] { "التاريخ", "المصدر", "العميل/المندوب", "المبلغ" } };
            rows.AddRange(Sales.Select(s => new[] { s.Date.ToString("yyyy-MM-dd"), s.Source, s.CustomerOrRep, s.Amount.ToString("N2") }));
            await _reportService.ExportToPdfAsync("تقرير المبيعات", rows, dlg.FileName);
            StatusMessage = "تم التصدير";
        }
    }
}
