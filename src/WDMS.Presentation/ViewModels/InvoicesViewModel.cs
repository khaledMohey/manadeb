using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WDMS.Application.DTOs;
using WDMS.Application.Interfaces;
using WDMS.Domain.Enums;

namespace WDMS.Presentation.ViewModels;

public partial class InvoicesViewModel : ViewModelBase
{
    private readonly ICustomerService _customerService;
    private readonly IProductService _productService;

    [ObservableProperty] private List<CustomerDto> _customers = [];
    [ObservableProperty] private List<ProductDto> _products = [];
    [ObservableProperty] private CustomerDto? _selectedCustomer;
    [ObservableProperty] private ProductDto? _selectedProduct;
    [ObservableProperty] private decimal _lineQty = 1;
    [ObservableProperty] private List<InvoiceLineDto> _lines = [];
    [ObservableProperty] private decimal _discount;
    [ObservableProperty] private decimal _paidAmount;
    [ObservableProperty] private PaymentMethod _paymentMethod = PaymentMethod.Cash;

    public Array PaymentMethods => Enum.GetValues(typeof(PaymentMethod));

    public InvoicesViewModel(ICustomerService customerService, IProductService productService)
    {
        _customerService = customerService;
        _productService = productService;
        _ = InitAsync();
    }

    private async Task InitAsync()
    {
        var c = await _customerService.GetAllAsync();
        if (c.Success) Customers = c.Data!.ToList();
        var p = await _productService.GetAllAsync();
        if (p.Success) Products = p.Data!.ToList();
    }

    [RelayCommand] private void AddLine()
    {
        if (SelectedProduct == null) return;
        Lines.Add(new InvoiceLineDto
        {
            ProductId = SelectedProduct.Id,
            Quantity = LineQty,
            UnitPrice = SelectedProduct.SalePrice
        });
    }

    [RelayCommand] private async Task CreateInvoiceAsync()
    {
        if (SelectedCustomer == null) { ErrorMessage = "اختر عميلاً"; return; }
        var dto = new InvoiceCreateDto
        {
            CustomerId = SelectedCustomer.Id,
            Items = Lines,
            Discount = Discount,
            PaidAmount = PaidAmount,
            PaymentMethod = PaymentMethod
        };
        var r = await _customerService.CreateInvoiceAsync(dto);
        if (r.Success) { StatusMessage = "تم إنشاء الفاتورة"; Lines = []; }
        else ErrorMessage = r.Error;
    }
}
