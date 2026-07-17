using Microsoft.Extensions.DependencyInjection;
using WDMS.Application.Interfaces;
using WDMS.Application.Services;

namespace WDMS.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IRawMaterialService, RawMaterialService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IRepresentativeService, RepresentativeService>();
        services.AddScoped<IDeliveryService, DeliveryService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IAttendanceService, AttendanceService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IReportService, ReportService>();
        return services;
    }
}
