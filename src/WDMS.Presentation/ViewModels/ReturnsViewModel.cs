using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WDMS.Application.DTOs;
using WDMS.Application.Interfaces;
using WDMS.Domain.Enums;

namespace WDMS.Presentation.ViewModels;

public partial class ReturnsViewModel : ViewModelBase
{
    private readonly IDeliveryService _deliveryService;

    [ObservableProperty] private List<DeliveryDto> _openDeliveries = [];
    [ObservableProperty] private DeliveryDto? _selectedDelivery;
    [ObservableProperty] private List<ReturnItemInputDto> _returnItems = [];
    [ObservableProperty] private decimal _collectedAmount;
    [ObservableProperty] private ReturnResultDto? _lastResult;

    public ReturnsViewModel(IDeliveryService deliveryService)
    {
        _deliveryService = deliveryService;
        _ = LoadAsync();
    }

    [RelayCommand] private async Task LoadAsync()
    {
        var r = await _deliveryService.GetDeliveriesAsync();
        if (r.Success)
            OpenDeliveries = r.Data!.Where(d => d.Status == DeliveryStatus.Open.ToString()).ToList();
    }

    [RelayCommand] private void SelectDelivery()
    {
        if (SelectedDelivery == null) return;
        ReturnItems = SelectedDelivery.Items.Select(i => new ReturnItemInputDto
        {
            ProductId = i.ProductId,
            ReturnedQuantity = 0
        }).ToList();
    }

    [RelayCommand] private async Task SettleAsync()
    {
        if (SelectedDelivery == null) return;
        IsBusy = true;
        var dto = new ReturnSettlementDto
        {
            DeliveryId = SelectedDelivery.Id,
            Items = ReturnItems,
            CollectedAmount = CollectedAmount
        };
        var r = await _deliveryService.SettleReturnAsync(dto);
        if (r.Success)
        {
            LastResult = r.Data;
            StatusMessage = $"مباع: {r.Data!.SoldValue:N2} | محصل: {r.Data.CollectedAmount:N2} | متبقي: {r.Data.RemainingOnRepresentative:N2}";
            await LoadAsync();
        }
        else ErrorMessage = r.Error;
        IsBusy = false;
    }
}
