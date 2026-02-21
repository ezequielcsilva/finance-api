using Finance.Common.Presentation.Endpoints;
using Finance.Modules.Analytics.Application.Dashboard.GetDashboardSummary;
using Finance.Modules.Analytics.Infrastructure.Dashboard;
using Finance.Modules.Analytics.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Modules.Analytics.Infrastructure;

public static class AnalyticsModule
{
    public static IServiceCollection AddAnalyticsModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddInfrastructure(configuration);

        services.AddEndpoints(Presentation.AssemblyReference.Assembly);

        return services;
    }

    private static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AnalyticsDbContext>((sp, options) =>
            options
                .UseNpgsql(
                    configuration.GetConnectionString("Database"),
                    npgsqlOptions => npgsqlOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Database.Schemas.Analytics))
                .UseSnakeCaseNamingConvention());

        services.AddScoped<IDashboardDataReader, DashboardDataReader>();
        services.AddScoped<IGetDashboardSummaryHandler, GetDashboardSummaryHandler>();
    }
}
