using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WDMS.Application.DTOs;
using WDMS.Application.Interfaces;
using WDMS.Domain.Enums;

namespace WDMS.Presentation.ViewModels;

public partial class InventoryViewModel : ViewModelBase
{
    private readonly IProductService _productService;

    [ObservableProperty] private List<ProductDto> _products = [];
    [ObservableProperty] private ProductDto? _selectedProduct;
    [ObservableProperty] private TransactionType _transactionType = TransactionType.In;
    [ObservableProperty] private decimal _quantity = 1;
    [ObservableProperty] private string? _reference;
    [ObservableProperty] private string? _notes;

    public Array TransactionTypes => Enum.GetValues(typeof(TransactionType));

    public InventoryViewModel(IProductService productService)
    {
        _productService = productService;
        _ = LoadAsync();
    }

    [RelayCommand] private async Task LoadAsync()
    {
        var result = await _productService.GetAllAsync();
        if (result.Success) Products = result.Data!.ToList();
    }

    [RelayCommand] private async Task RecordAsync()
    {
        if (SelectedProduct == null) { ErrorMessage = "اختر منتجاً"; return; }
        IsBusy = true;
        var result = await _productService.RecordTransactionAsync(
            SelectedProduct.Id, TransactionType, Quantity, Reference, Notes);
        if (result.Success) { StatusMessage = "تم تسجيل الحركة"; await LoadAsync(); }
        else ErrorMessage = result.Error;
        IsBusy = false;
    }
}
