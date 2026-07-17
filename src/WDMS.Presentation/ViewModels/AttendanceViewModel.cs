using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WDMS.Application.DTOs;
using WDMS.Application.Interfaces;
namespace WDMS.Presentation.ViewModels;

public partial class AttendanceViewModel : ViewModelBase
{
    private readonly IAttendanceService _attendanceService;
    private readonly IRepresentativeService _repService;

    [ObservableProperty] private List<RepresentativeDto> _representatives = [];
    [ObservableProperty] private RepresentativeDto? _selectedRep;
    [ObservableProperty] private List<AttendanceDto> _records = [];
    [ObservableProperty] private decimal _monthlySalary;
    [ObservableProperty] private int _year = DateTime.Now.Year;
    [ObservableProperty] private int _month = DateTime.Now.Month;

    public AttendanceViewModel(IAttendanceService attendanceService, IRepresentativeService repService)
    {
        _attendanceService = attendanceService;
        _repService = repService;
        _ = InitAsync();
    }

    private async Task InitAsync()
    {
        var r = await _repService.GetAllAsync();
        if (r.Success) Representatives = r.Data!.Where(x => x.IsActive).ToList();
    }

    [RelayCommand] private async Task CheckInAsync()
    {
        if (SelectedRep == null) return;
        var r = await _attendanceService.CheckInAsync(SelectedRep.Id);
        if (r.Success) StatusMessage = "تم تسجيل الحضور";
        else ErrorMessage = r.Error;
    }

    [RelayCommand] private async Task CheckOutAsync()
    {
        if (SelectedRep == null) return;
        var r = await _attendanceService.CheckOutAsync(SelectedRep.Id);
        if (r.Success) StatusMessage = $"تم الانصراف - ساعات: {r.Data!.WorkHours:N2}";
        else ErrorMessage = r.Error;
    }

    [RelayCommand] private async Task LoadRecordsAsync()
    {
        if (SelectedRep == null) return;
        var from = new DateTime(Year, Month, 1);
        var to = from.AddMonths(1).AddDays(-1);
        var r = await _attendanceService.GetByRepresentativeAsync(SelectedRep.Id, from, to);
        if (r.Success) Records = r.Data!.ToList();
    }

    [RelayCommand] private async Task CalcSalaryAsync()
    {
        if (SelectedRep == null) return;
        var r = await _attendanceService.CalculateMonthlySalaryAsync(SelectedRep.Id, Year, Month);
        if (r.Success) { MonthlySalary = r.Data; StatusMessage = $"المستحق: {MonthlySalary:N2}"; }
    }
}
