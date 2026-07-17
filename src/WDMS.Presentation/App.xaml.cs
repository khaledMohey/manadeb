using System.IO;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WDMS.Infrastructure;
using WDMS.Infrastructure.Data;
using WDMS.Presentation.ViewModels;
using WDMS.Presentation.Views;

namespace WDMS.Presentation;

public partial class App : System.Windows.Application
{
    public static IHost HostApp { get; private set; } = null!;

    private async void OnStartup(object sender, StartupEventArgs e)
    {
        DispatcherUnhandledException += (_, args) =>
        {
            MessageBox.Show($"حدث خطأ:\n{args.Exception.Message}", "خطأ", MessageBoxButton.OK, MessageBoxImage.Error);
            args.Handled = true;
        };

        HostApp = Microsoft.Extensions.Hosting.Host.CreateDefaultBuilder()
            .ConfigureAppConfiguration(cfg =>
            {
                cfg.SetBasePath(AppContext.BaseDirectory);
                cfg.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            })
            .ConfigureServices((ctx, services) =>
            {
                var provider = ctx.Configuration["DatabaseProvider"] ?? "Sqlite";
                var conn = provider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase)
                    ? ctx.Configuration.GetConnectionString("SqlServer")
                    : ctx.Configuration.GetConnectionString("Sqlite");
                conn ??= "Data Source=wdms.db";
                services.AddInfrastructure(conn, provider);
                services.AddTransient<MainViewModel>();
                services.AddTransient<DashboardViewModel>();
                services.AddTransient<ProductsViewModel>();
                services.AddTransient<InventoryViewModel>();
                services.AddTransient<RepresentativesViewModel>();
                services.AddTransient<DeliveriesViewModel>();
                services.AddTransient<ReturnsViewModel>();
                services.AddTransient<RepSummaryViewModel>();
                services.AddTransient<CustomersViewModel>();
                services.AddTransient<InvoicesViewModel>();
                services.AddTransient<AttendanceViewModel>();
                services.AddTransient<ReportsViewModel>();
            })
            .Build();

        await HostApp.StartAsync();

        try
        {
            using var scope = HostApp.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<WdmsDbContext>();
            await WDMS.Infrastructure.Data.DatabaseBootstrap.EnsureAsync(db);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"تعذر تهيئة قاعدة البيانات:\n{ex.Message}\n\nراجع DatabaseProvider و ConnectionStrings في appsettings.json",
                "خطأ قاعدة البيانات", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        var main = HostApp.Services.GetRequiredService<MainViewModel>();
        new MainWindow { DataContext = main }.Show();
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        await HostApp.StopAsync();
        HostApp.Dispose();
        base.OnExit(e);
    }
}
