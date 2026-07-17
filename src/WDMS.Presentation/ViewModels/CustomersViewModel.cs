using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WDMS.Application.DTOs;
using WDMS.Application.Interfaces;
using WDMS.Domain.Enums;

namespace WDMS.Presentation.ViewModels;

public partial class CustomersViewModel : ViewModelBase
{
    private readonly ICustomerService _service;

    [ObservableProperty] private string _searchText = "";
    [ObservableProperty] private List<CustomerDto> _customers = [];
    [ObservableProperty] private CustomerDto? _selected;
    [ObservableProperty] private CustomerDto _editModel = new() { IsActive = true };
    [ObservableProperty] private decimal _paymentAmount;
    [ObservableProperty] private PaymentMethod _paymentMethod = PaymentMethod.Cash;
    [ObservableProperty] private List<CustomerStatementLineDto> _statement = [];

    public Array PaymentMethods => Enum.GetValues(typeof(PaymentMethod));

    public CustomersViewModel(ICustomerService service)
    {
        _service = service;
        _ = LoadAsync();
    }

    [RelayCommand] private async Task LoadAsync()
    {
        var r = await _service.GetAllAsync(SearchText);
        if (r.Success) Customers = r.Data!.ToList();
    }

    [RelayCommand] private void New() { Selected = null; EditModel = new CustomerDto { IsActive = true }; }

    [RelayCommand] private void Select()
    {
        if (Selected != null)
            EditModel = new CustomerDto { Name = Selected.Name, Phone = Selected.Phone, CreditLimit = Selected.CreditLimit, IsActive = Selected.IsActive };
    }

    [RelayCommand] private async Task SaveAsync()
    {
        var r = Selected == null ? await _service.CreateAsync(EditModel) : await _service.UpdateAsync(Selected.Id, EditModel);
        if (r.Success) { StatusMessage = "تم الحفظ"; await LoadAsync(); }
    }

    [RelayCommand] private async Task AddPaymentAsync()
    {
        if (Selected == null) return;
        var r = await _service.AddPaymentAsync(new PaymentCreateDto
        {
            CustomerId = Selected.Id,
            Amount = PaymentAmount,
            Method = PaymentMethod,
            IsDirectToWarehouse = PaymentMethod == PaymentMethod.Transfer
        });
        if (r.Success) { StatusMessage = "تم تسجيل الدفعة"; await LoadAsync(); }
    }

    [RelayCommand] private async Task LoadStatementAsync()
    {
        if (Selected == null) return;
        var r = await _service.GetStatementAsync(Selected.Id, null, null);
        if (r.Success) Statement = r.Data!.ToList();
    }
}
