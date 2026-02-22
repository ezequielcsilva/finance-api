using System.Reflection;
using Finance.Common.Application.EventBus;
using Finance.Common.Presentation.Endpoints;
using Finance.Modules.Analytics.Application.Dashboard.GetDashboardSummary;
using Finance.Modules.Analytics.Infrastructure.Dashboard;
using Finance.Modules.Analytics.Infrastructure.Database;
using Finance.Modules.Analytics.Infrastructure.Inbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace Finance.Modules.Analytics.Infrastructure;

public static class AnalyticsModule
{
    public static void ConfigureConsumers(IBusRegistrationConfigurator configure)
    {
        configure.AddConsumer<Inbox.TransactionCreatedAnalyticsConsumer>();
        configure.AddConsumer<Inbox.LedgerCreatedAnalyticsConsumer>();
        configure.AddConsumer<Inbox.PlannedTransactionScheduledAnalyticsConsumer>();
    }

    public static IServiceCollection AddAnalyticsModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddInfrastructure(configuration);
        services.AddIntegrationEventHandlers(typeof(AnalyticsModule).Assembly);
        services.AddEndpoints(Presentation.AssemblyReference.Assembly);

        return services;
    }

    private static IServiceCollection AddIntegrationEventHandlers(
        this IServiceCollection services,
        Assembly assembly)
    {
        Type[] handlerTypes = assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract &&
                        t.GetInterfaces().Any(i =>
                            i.IsGenericType &&
                            i.GetGenericTypeDefinition() == typeof(IIntegrationEventHandler<>)))
            .ToArray();

        foreach (Type handlerType in handlerTypes)
        {
            services.AddScoped(handlerType);
        }

        return services;
    }

    private static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<AnalyticsInboxOptions>(
            configuration.GetSection(AnalyticsInboxOptions.SectionName));
        services.ConfigureOptions<ConfigureProcessAnalyticsInboxJob>();

        services.AddDbContext<AnalyticsDbContext>((sp, options) =>
            options
                .UseNpgsql(
                    configuration.GetConnectionString("Database"),
                    npgsqlOptions => npgsqlOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Database.Schemas.Analytics))
                .UseSnakeCaseNamingConvention());

        services.AddScoped<IDashboardDataReader, DashboardDataReader>();
    }
}
