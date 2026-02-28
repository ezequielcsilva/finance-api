using System.Reflection;
using Finance.Common.Application.EventBus;
using Finance.Common.Application.Messaging;
using Finance.Common.Infrastructure.Outbox;
using Finance.Common.Presentation.Endpoints;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Accounts.CreateAccount;
using Finance.Modules.Ledgers.Application.Accounts.GetAccounts;
using Finance.Modules.Ledgers.Application.Banks;
using Finance.Modules.Ledgers.Application.Bills;
using Finance.Modules.Ledgers.Application.CategoryBudgets;
using Finance.Modules.Ledgers.Application.CostCenters;
using Finance.Modules.Ledgers.Application.Categories;
using Finance.Modules.Ledgers.Application.Export;
using Finance.Modules.Ledgers.Application.FinancialInsights;
using Finance.Modules.Ledgers.Application.Imports;
using Finance.Modules.Ledgers.Application.Goals;
using Finance.Modules.Ledgers.Application.LedgerPeriods;
using Finance.Modules.Ledgers.Application.InstallmentPlans;
using Finance.Modules.Ledgers.Application.Ledgers.CreateLedger;
using Finance.Modules.Ledgers.Application.PlannedTransactions;
using Finance.Modules.Ledgers.Application.Reconciliation;
using Finance.Modules.Ledgers.Application.Transactions.CreateTransaction;
using Finance.Modules.Ledgers.Application.TransferPlans;
using Finance.Modules.Ledgers.Infrastructure.Accounts;
using Finance.Modules.Ledgers.Infrastructure.Bills;
using Finance.Modules.Ledgers.Infrastructure.Categories;
using Finance.Modules.Ledgers.Infrastructure.CategoryBudgets;
using Finance.Modules.Ledgers.Infrastructure.CostCenters;
using Finance.Modules.Ledgers.Infrastructure.Export;
using Finance.Modules.Ledgers.Infrastructure.Database;
using Finance.Modules.Ledgers.Infrastructure.FinancialInsights;
using Finance.Modules.Ledgers.Infrastructure.Goals;
using Finance.Modules.Ledgers.Infrastructure.LedgerPeriods;
using Finance.Modules.Ledgers.Infrastructure.Imports;
using Finance.Modules.Ledgers.Infrastructure.InstallmentPlans;
using Finance.Modules.Ledgers.Infrastructure.InstallmentSettlements;
using Finance.Modules.Ledgers.Infrastructure.Ledgers;
using Finance.Modules.Ledgers.Infrastructure.PlannedTransactions;
using Finance.Modules.Ledgers.Infrastructure.Reconciliation;
using Finance.Modules.Ledgers.Infrastructure.Transactions;
using Finance.Modules.Ledgers.Infrastructure.TransferPlans;
using Finance.Modules.Ledgers.Infrastructure.Lgpd;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace Finance.Modules.Ledgers.Infrastructure;

public static class LedgerModule
{
    /// <summary>
    /// Registra um consumer genérico por tipo de integration event que o módulo Ledger consome.
    /// Padrão Evently: descobre os tipos a partir dos IIntegrationEventHandler e adiciona IntegrationEventConsumer&lt;T&gt;.
    /// </summary>
    public static void ConfigureConsumers(IBusRegistrationConfigurator configure)
    {
        Assembly presentationAssembly = Presentation.AssemblyReference.Assembly;

        Type[] integrationEventTypes = presentationAssembly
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
            .Where(t => t.IsClass && !t.IsAbstract && !t.IsGenericTypeDefinition &&
                        t.GetInterfaces().Any(i =>
                            i.IsGenericType &&
                            i.GetGenericTypeDefinition() == typeof(IDomainEventHandler<>)))
            .ToArray();

        foreach (Type handlerType in handlerTypes)
        {
            services.AddScoped(handlerType);

            Type domainEvent = handlerType
                .GetInterfaces()
                .First(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IDomainEventHandler<>))
                .GetGenericArguments()[0];

            Type closedIdempotentHandler = typeof(Outbox.IdempotentDomainEventHandler<>).MakeGenericType(domainEvent);
            services.Decorate(handlerType, closedIdempotentHandler);
        }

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
        services.Configure<FinancialInsightsOptions>(
            configuration.GetSection(FinancialInsightsOptions.SectionName));
        services.Configure<Outbox.OutboxOptions>(
            configuration.GetSection(Outbox.OutboxOptions.SectionName));
        services.Configure<LgpdOptions>(configuration.GetSection(LgpdOptions.SectionName));

        services.AddQuartz();

        services.ConfigureOptions<Outbox.ConfigureProcessOutboxJob>();
        services.ConfigureOptions<ConfigureReconciliationJob>();
        services.ConfigureOptions<ConfigureLgpdRetentionJob>();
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
        services.AddScoped<IBankRepository, BankRepository>();
        services.AddScoped<IAccountWithBalanceReader, AccountWithBalanceReader>();
        services.AddScoped<IAccountBalanceReader, AccountBalanceReader>();
        services.AddScoped<ITransactionRepository, TransactionRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<ICategoryBudgetRepository, CategoryBudgetRepository>();
        services.AddScoped<ICostCenterRepository, CostCenterRepository>();
        services.AddScoped<IGetExportTransactionsRepository, ExportTransactionsRepository>();
        services.AddScoped<ICategorySeeder, CategorySeeder>();
        services.AddScoped<IBillRepository, BillRepository>();
        services.AddScoped<IBillPaymentRepository, BillPaymentRepository>();
        services.AddScoped<ITransferPlanRepository, TransferPlanRepository>();
        services.AddScoped<IPlannedTransactionRepository, PlannedTransactionRepository>();
        services.AddScoped<IGoalRepository, GoalRepository>();
        services.AddScoped<ILedgerPeriodRepository, LedgerPeriodRepository>();
        services.AddScoped<IGetPotentialDuplicatesRepository, GetPotentialDuplicatesRepository>();
        services.AddScoped<IReconciliationRepository, ReconciliationRepository>();
        services.AddScoped<IGetReconciliationDiscrepanciesRepository, GetReconciliationDiscrepanciesRepository>();
        services.AddScoped<IInstallmentPlanRepository, InstallmentPlanRepository>();
        services.AddScoped<IInstallmentSettlementRepository, InstallmentSettlementRepository>();
        services.AddSingleton<IBackgroundImportQueue, BackgroundImportQueue>();
        services.AddScoped<IImportCsvParser, ImportCsvParser>();
        services.AddScoped<IImportOfxParser, ImportOfxParser>();
        services.AddHostedService<ImportBackgroundService>();
        services.AddHostedService<Operacional.OperacionalMetricsReporter>();
        services.AddScoped<IAlertRepository, AlertRepository>();
        services.AddScoped<IAiAdviceLogRepository, AiAdviceLogRepository>();
        services.AddScoped<ITenantAiAdviceSettingsRepository, TenantAiAdviceSettingsRepository>();

        services.AddSingleton<IBackgroundAdviceQueue, BackgroundAdviceQueue>();
        services.AddScoped<IFinancialSnapshotReader, FinancialSnapshotReader>();
        services.AddScoped<IFinancialInsightsOrchestrator, FinancialInsightsOrchestrator>();
        services.AddScoped<IAiAdviceService, AiAdviceService>();
        RegisterAiAdviceProvider(services, configuration);
        services.AddHostedService<AiAdviceBackgroundService>();

    }

    private static void RegisterAiAdviceProvider(IServiceCollection services, IConfiguration configuration)
    {
        FinancialInsightsOptions? options = configuration
            .GetSection(FinancialInsightsOptions.SectionName)
            .Get<FinancialInsightsOptions>();

        bool useHttpProvider = !string.IsNullOrWhiteSpace(options?.AiProviderBaseUrl) &&
            !string.IsNullOrWhiteSpace(options?.AiProviderApiKey);

        if (useHttpProvider)
        {
            services.AddHttpClient<IAiAdviceProvider, HttpAiAdviceProvider>((sp, client) =>
            {
                FinancialInsightsOptions opts = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<FinancialInsightsOptions>>().Value;
                client.BaseAddress = new Uri(opts.AiProviderBaseUrl!.TrimEnd(Path.AltDirectorySeparatorChar) + Path.AltDirectorySeparatorChar);
                client.Timeout = TimeSpan.FromSeconds(opts.AiProviderTimeoutSeconds);
            });
        }
        else
        {
            services.AddScoped<IAiAdviceProvider, StubAiAdviceProvider>();
        }
    }
}
