using System.Windows.Input;
using WDMS.Presentation.ViewModels;

namespace WDMS.Presentation.Views;

public partial class ProductsView
{
    public ProductsView() => InitializeComponent();

    private void OnSelect(object sender, MouseButtonEventArgs e)
    {
        if (DataContext is ProductsViewModel vm)
            vm.SelectProductCommand.Execute(null);
    }
}
