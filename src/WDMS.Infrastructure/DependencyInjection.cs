using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WDMS.Application;
using WDMS.Application.Interfaces;
using WDMS.Infrastructure.Data;
using WDMS.Infrastructure.Repositories;

namespace WDMS.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString,
        string provider = "SqlServer")
    {
        services.AddDbContext<WdmsDbContext>(options =>
        {
            if (string.Equals(provider, "Sqlite", StringComparison.OrdinalIgnoreCase))
                options.UseSqlite(connectionString);
            else
                options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure(3));
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddApplication();

        return services;
    }
}
