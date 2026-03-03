using System.Reflection;
using Finance.Common.Application.EventBus;
using Finance.Common.Presentation.Endpoints;
using Finance.Modules.Reporting.Application.Dashboard.GetBudgetVsActual;
using Finance.Modules.Reporting.Application.Dashboard.GetDashboardByCategory;
using Finance.Modules.Reporting.Application.Dashboard.GetDashboardSummary;
using Finance.Modules.Reporting.Application.Transactions.ListTransactions;
using Finance.Modules.Reporting.Infrastructure.Dashboard;
using Finance.Modules.Reporting.Infrastructure.Transactions;
using Finance.Modules.Reporting.Infrastructure.Database;
using Finance.Modules.Reporting.Infrastructure.Inbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace Finance.Modules.Reporting.Infrastructure;

public static class ReportingModule
{
    /// <summary>
    /// Registra um consumer genérico por tipo de integration event que o módulo Reporting consome.
    /// Padrão Evently: descobre os tipos a partir dos IIntegrationEventHandler e adiciona IntegrationEventConsumer&lt;T&gt;.
    /// </summary>
    public static void ConfigureConsumers(IBusRegistrationConfigurator configure)
    {
        Assembly infrastructureAssembly = typeof(ReportingModule).Assembly;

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

    public static IServiceCollection AddReportingModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddInfrastructure(configuration);
        services.AddIntegrationEventHandlers(typeof(ReportingModule).Assembly);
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
        services.Configure<ReportingInboxOptions>(
            configuration.GetSection(ReportingInboxOptions.SectionName));
        services.ConfigureOptions<ConfigureProcessReportingInboxJob>();

        services.AddDbContext<ReportingDbContext>((sp, options) =>
            options
                .UseNpgsql(
                    configuration.GetConnectionString("Database"),
                    npgsqlOptions => npgsqlOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Database.Schemas.Reporting))
                .UseSnakeCaseNamingConvention());

        services.AddScoped<IDashboardDataReader, DashboardDataReader>();
        services.AddScoped<IDashboardByCategoryDataReader, DashboardByCategoryDataReader>();
        services.AddScoped<IBudgetVsActualDataReader, BudgetVsActualDataReader>();
        services.AddScoped<ITransactionTimelineReader, TransactionTimelineReader>();
    }
}
