using CommunityToolkit.Mvvm.Input;
using WDMS.Application.DTOs;
using WDMS.Application.Interfaces;

namespace WDMS.Presentation.ViewModels;

public partial class RepSummaryViewModel : ViewModelBase
{
    private readonly IDeliveryService _deliveryService;

    public List<RepresentativeSummaryDto> Summaries { get; set; } = [];

    public RepSummaryViewModel(IDeliveryService deliveryService)
    {
        _deliveryService = deliveryService;
        _ = LoadAsync();
    }

    [RelayCommand] private async Task LoadAsync()
    {
        IsBusy = true;
        var r = await _deliveryService.GetRepresentativeSummariesAsync();
        if (r.Success)
        {
            Summaries = r.Data!.ToList();
            OnPropertyChanged(nameof(Summaries));
        }
        IsBusy = false;
    }
}
