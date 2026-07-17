using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WDMS.Application.DTOs;
using WDMS.Application.Interfaces;

namespace WDMS.Presentation.ViewModels;

public partial class RepresentativesViewModel : ViewModelBase
{
    private readonly IRepresentativeService _service;

    [ObservableProperty] private List<RepresentativeDto> _representatives = [];
    [ObservableProperty] private RepresentativeDto? _selected;
    [ObservableProperty] private RepresentativeDto _editModel = new() { IsActive = true };

    public RepresentativesViewModel(IRepresentativeService service)
    {
        _service = service;
        _ = LoadAsync();
    }

    [RelayCommand] private async Task LoadAsync()
    {
        var r = await _service.GetAllAsync();
        if (r.Success) Representatives = r.Data!.ToList();
    }

    [RelayCommand] private void New() { Selected = null; EditModel = new RepresentativeDto { IsActive = true }; }

    [RelayCommand] private void Select()
    {
        if (Selected != null) EditModel = new RepresentativeDto
        {
            Name = Selected.Name, Phone = Selected.Phone, Address = Selected.Address,
            HourlyRate = Selected.HourlyRate, IsActive = Selected.IsActive
        };
    }

    [RelayCommand] private async Task SaveAsync()
    {
        var r = Selected == null ? await _service.CreateAsync(EditModel) : await _service.UpdateAsync(Selected.Id, EditModel);
        if (r.Success) { StatusMessage = "تم الحفظ"; await LoadAsync(); } else ErrorMessage = r.Error;
    }

    [RelayCommand] private async Task DeleteAsync()
    {
        if (Selected == null) return;
        var r = await _service.DeleteAsync(Selected.Id);
        if (r.Success) await LoadAsync();
    }
}
