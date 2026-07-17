using CommunityToolkit.Mvvm.ComponentModel;

namespace WDMS.Presentation.ViewModels;

public partial class ViewModelBase : ObservableObject
{
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private string? _statusMessage;
    [ObservableProperty] private string? _errorMessage;

    protected void ClearMessages()
    {
        ErrorMessage = null;
        StatusMessage = null;
    }
}
