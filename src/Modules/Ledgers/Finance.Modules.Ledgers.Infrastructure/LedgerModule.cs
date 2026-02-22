using System.Reflection;
using Finance.Common.Application.EventBus;
using Finance.Common.Application.Messaging;
using Finance.Common.Infrastructure.Outbox;
using Finance.Common.Presentation.Endpoints;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Accounts.CreateAccount;
using Finance.Modules.Ledgers.Application.Accounts.GetAccounts;
using Finance.Modules.Ledgers.Application.Bills;
using Finance.Modules.Ledgers.Application.Categories;
using Finance.Modules.Ledgers.Application.FinancialInsights;
using Finance.Modules.Ledgers.Application.Goals;
using Finance.Modules.Ledgers.Application.Ledgers.CreateLedger;
using Finance.Modules.Ledgers.Application.PlannedTransactions;
using Finance.Modules.Ledgers.Application.Transactions.CreateTransaction;
using Finance.Modules.Ledgers.Application.TransferPlans;
using Finance.Modules.Ledgers.Infrastructure.Accounts;
using Finance.Modules.Ledgers.Infrastructure.Bills;
using Finance.Modules.Ledgers.Infrastructure.Categories;
using Finance.Modules.Ledgers.Infrastructure.Database;
using Finance.Modules.Ledgers.Infrastructure.FinancialInsights;
using Finance.Modules.Ledgers.Infrastructure.Goals;
using Finance.Modules.Ledgers.Infrastructure.Ledgers;
using Finance.Modules.Ledgers.Infrastructure.PlannedTransactions;
using Finance.Modules.Ledgers.Infrastructure.Transactions;
using Finance.Modules.Ledgers.Infrastructure.TransferPlans;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace Finance.Modules.Ledgers.Infrastructure;

public static class LedgerModule
{
    public static void ConfigureConsumers(IBusRegistrationConfigurator configure)
    {
        configure.AddConsumer<Inbox.TenantCreatedIntegrationEventConsumer>();
    }

    public static IServiceCollection AddLedgerModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddInfrastructure(configuration);
        services.AddDomainEventHandlers(Application.AssemblyReference.Assembly);
        services.AddIntegrationEventHandlers(Presentation.AssemblyReference.Assembly);
        services.AddEndpoints(Presentation.AssemblyReference.Assembly);

        return services;
    }

    private static IServiceCollection AddDomainEventHandlers(
        this IServiceCollection services,
        Assembly assembly)
    {
        Type[] handlerTypes = assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract &&
                        t.GetInterfaces().Any(i =>
                            i.IsGenericType &&
                            i.GetGenericTypeDefinition() == typeof(IDomainEventHandler<>)))
            .ToArray();

        foreach (Type handlerType in handlerTypes)
        {
            services.AddScoped(handlerType);
        }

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
        services.Configure<FinancialInsightsOptions>(
            configuration.GetSection(FinancialInsightsOptions.SectionName));
        services.Configure<Outbox.OutboxOptions>(
            configuration.GetSection(Outbox.OutboxOptions.SectionName));

        services.AddQuartz();

        services.ConfigureOptions<Outbox.ConfigureProcessOutboxJob>();
        services.Configure<Inbox.InboxOptions>(
            configuration.GetSection(Inbox.InboxOptions.SectionName));
        services.ConfigureOptions<Inbox.ConfigureProcessInboxJob>();

        services.AddQuartzHostedService(options => options.WaitForJobsToComplete = true);

        services.AddDbContext<LedgerDbContext>((sp, options) =>
            options
                .AddInterceptors(sp.GetRequiredService<InsertOutboxMessagesInterceptor>())
                .UseNpgsql(
                    configuration.GetConnectionString("Database"),
                    npgsqlOptions => npgsqlOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Database.Schemas.Ledger))
                .UseSnakeCaseNamingConvention());

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<LedgerDbContext>());

        services.AddScoped<ILedgerRepository, LedgerRepository>();
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<IAccountWithBalanceReader, AccountWithBalanceReader>();
        services.AddScoped<ITransactionRepository, TransactionRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<ICategorySeeder, CategorySeeder>();
        services.AddScoped<IBillRepository, BillRepository>();
        services.AddScoped<ITransferPlanRepository, TransferPlanRepository>();
        services.AddScoped<IPlannedTransactionRepository, PlannedTransactionRepository>();
        services.AddScoped<IGoalRepository, GoalRepository>();
        services.AddScoped<IAlertRepository, AlertRepository>();
        services.AddScoped<IAiAdviceLogRepository, AiAdviceLogRepository>();
        services.AddScoped<ITenantAiAdviceSettingsRepository, TenantAiAdviceSettingsRepository>();

        services.AddSingleton<IBackgroundAdviceQueue, BackgroundAdviceQueue>();
        services.AddScoped<IFinancialSnapshotReader, FinancialSnapshotReader>();
        services.AddScoped<IFinancialInsightsOrchestrator, FinancialInsightsOrchestrator>();
        services.AddScoped<IAiAdviceService, AiAdviceService>();
        services.AddScoped<IAiAdviceProvider, StubAiAdviceProvider>();
        services.AddHostedService<AiAdviceBackgroundService>();

    }
}
