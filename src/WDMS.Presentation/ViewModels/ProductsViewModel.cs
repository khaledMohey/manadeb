using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WDMS.Application.DTOs;
using WDMS.Application.Interfaces;

namespace WDMS.Presentation.ViewModels;

public partial class ProductsViewModel : ViewModelBase
{
    private readonly IProductService _productService;

    [ObservableProperty] private string _searchText = "";
    [ObservableProperty] private List<ProductDto> _products = [];
    [ObservableProperty] private ProductDto? _selectedProduct;
    [ObservableProperty] private ProductCreateUpdateDto _editModel = new();

    public ProductsViewModel(IProductService productService)
    {
        _productService = productService;
        _ = LoadAsync();
    }

    [RelayCommand] private async Task LoadAsync()
    {
        IsBusy = true;
        var result = await _productService.GetAllAsync(SearchText);
        if (result.Success) Products = result.Data!.ToList();
        else ErrorMessage = result.Error;
        IsBusy = false;
    }

    [RelayCommand] private void NewProduct()
    {
        SelectedProduct = null;
        EditModel = new ProductCreateUpdateDto { Unit = "قطعة" };
    }

    [RelayCommand] private void SelectProduct()
    {
        if (SelectedProduct == null) return;
        EditModel = new ProductCreateUpdateDto
        {
            Name = SelectedProduct.Name,
            Code = SelectedProduct.Code,
            CurrentQuantity = SelectedProduct.CurrentQuantity,
            SalePrice = SelectedProduct.SalePrice,
            PurchasePrice = SelectedProduct.PurchasePrice,
            Unit = SelectedProduct.Unit,
            MinimumStock = SelectedProduct.MinimumStock,
            Notes = SelectedProduct.Notes
        };
    }

    [RelayCommand] private async Task SaveAsync()
    {
        try
        {
            IsBusy = true;
            ClearMessages();
            var result = SelectedProduct == null
                ? await _productService.CreateAsync(EditModel)
                : await _productService.UpdateAsync(SelectedProduct.Id, EditModel);
            if (result.Success) { StatusMessage = "تم الحفظ"; await LoadAsync(); }
            else ErrorMessage = result.Error;
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally { IsBusy = false; }
    }

    [RelayCommand] private async Task DeleteAsync()
    {
        if (SelectedProduct == null) return;
        IsBusy = true;
        var result = await _productService.DeleteAsync(SelectedProduct.Id);
        if (result.Success) { StatusMessage = "تم الحذف"; await LoadAsync(); }
        else ErrorMessage = result.Error;
        IsBusy = false;
    }
}
