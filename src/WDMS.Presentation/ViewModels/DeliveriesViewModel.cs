using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WDMS.Application.DTOs;
using WDMS.Application.Interfaces;

namespace WDMS.Presentation.ViewModels;

public partial class DeliveriesViewModel : ViewModelBase
{
    private readonly IDeliveryService _deliveryService;
    private readonly IRepresentativeService _repService;
    private readonly IProductService _productService;

    [ObservableProperty] private List<RepresentativeDto> _representatives = [];
    [ObservableProperty] private List<ProductDto> _products = [];
    [ObservableProperty] private List<DeliveryDto> _deliveries = [];
    [ObservableProperty] private RepresentativeDto? _selectedRep;
    [ObservableProperty] private ProductDto? _selectedProduct;
    [ObservableProperty] private decimal _itemQuantity = 1;
    [ObservableProperty] private List<DeliveryItemDto> _cartItems = [];
    [ObservableProperty] private string? _notes;

    public DeliveriesViewModel(IDeliveryService deliveryService, IRepresentativeService repService, IProductService productService)
    {
        _deliveryService = deliveryService;
        _repService = repService;
        _productService = productService;
        _ = InitAsync();
    }

    private async Task InitAsync()
    {
        var reps = await _repService.GetAllAsync();
        if (reps.Success) Representatives = reps.Data!.Where(r => r.IsActive).ToList();
        var prods = await _productService.GetAllAsync();
        if (prods.Success) Products = prods.Data!.ToList();
        await LoadDeliveriesAsync();
    }

    [RelayCommand] private async Task LoadDeliveriesAsync()
    {
        var r = await _deliveryService.GetDeliveriesAsync();
        if (r.Success) Deliveries = r.Data!.ToList();
    }

    [RelayCommand] private void AddToCart()
    {
        if (SelectedProduct == null) return;
        CartItems.Add(new DeliveryItemDto
        {
            ProductId = SelectedProduct.Id,
            ProductName = SelectedProduct.Name,
            Quantity = ItemQuantity,
            UnitPrice = SelectedProduct.SalePrice,
            TotalPrice = ItemQuantity * SelectedProduct.SalePrice
        });
        OnPropertyChanged(nameof(CartItems));
    }

    [RelayCommand] private async Task CreateDeliveryAsync()
    {
        if (SelectedRep == null) { ErrorMessage = "اختر مندوباً"; return; }
        if (CartItems.Count == 0) { ErrorMessage = "أضف منتجات"; return; }
        IsBusy = true;
        var r = await _deliveryService.CreateDeliveryAsync(SelectedRep.Id, CartItems, Notes);
        if (r.Success) { StatusMessage = "تم إنشاء إذن التسليم"; CartItems = []; await LoadDeliveriesAsync(); }
        else ErrorMessage = r.Error;
        IsBusy = false;
    }
}
