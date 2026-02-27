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
    /// <summary>
    /// Registra um consumer genérico por tipo de integration event que o módulo Analytics consome.
    /// Padrão Evently: descobre os tipos a partir dos IIntegrationEventHandler e adiciona IntegrationEventConsumer&lt;T&gt;.
    /// </summary>
    public static void ConfigureConsumers(IBusRegistrationConfigurator configure)
    {
        Assembly infrastructureAssembly = typeof(AnalyticsModule).Assembly;

        Type[] integrationEventTypes = infrastructureAssembly
            .GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && !t.IsGenericTypeDefinition &&
                        t.GetInterfaces().Any(i =>
                            i.IsGenericType &&
                            i.GetGenericTypeDefinition() == typeof(IIntegrationEventHandler<>)))
            .Select(t =>
            {
                Type handlerInterface = t.GetInterfaces()
                    .First(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IIntegrationEventHandler<>));
                return handlerInterface.GetGenericArguments()[0];
            })
            .Where(t => t.IsClass)
            .Distinct()
            .ToArray();

        foreach (Type eventType in integrationEventTypes)
        {
            Type consumerType = typeof(Inbox.IntegrationEventConsumer<>).MakeGenericType(eventType);
            configure.AddConsumer(consumerType);
        }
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
            .Where(t => t.IsClass && !t.IsAbstract && !t.IsGenericTypeDefinition &&
                        t.GetInterfaces().Any(i =>
                            i.IsGenericType &&
                            i.GetGenericTypeDefinition() == typeof(IIntegrationEventHandler<>)))
            .ToArray();

        foreach (Type handlerType in handlerTypes)
        {
            services.AddScoped(handlerType);

            Type integrationEvent = handlerType
                .GetInterfaces()
                .First(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IIntegrationEventHandler<>))
                .GetGenericArguments()[0];

            Type closedIdempotentHandler = typeof(Inbox.IdempotentIntegrationEventHandler<>).MakeGenericType(integrationEvent);
            services.Decorate(handlerType, closedIdempotentHandler);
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
