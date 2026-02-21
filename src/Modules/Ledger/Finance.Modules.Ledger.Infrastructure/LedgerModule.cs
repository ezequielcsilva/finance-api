using Finance.Common.Infrastructure.Outbox;
using Finance.Common.Presentation.Endpoints;
using Finance.Modules.Ledger.Application.Abstractions.Data;
using Finance.Modules.Ledger.Application.Bills;
using Finance.Modules.Ledger.Application.Categories;
using Finance.Modules.Ledger.Application.FinancialInsights;
using Finance.Modules.Ledger.Infrastructure.Accounts;
using Finance.Modules.Ledger.Infrastructure.FinancialInsights;
using Finance.Modules.Ledger.Infrastructure.Goals;
using Finance.Modules.Ledger.Infrastructure.Bills;
using Finance.Modules.Ledger.Infrastructure.Categories;
using Finance.Modules.Ledger.Infrastructure.Database;
using Finance.Modules.Ledger.Infrastructure.Ledgers;
using Finance.Modules.Ledger.Infrastructure.PlannedTransactions;
using Finance.Modules.Ledger.Infrastructure.TransferPlans;
using Finance.Modules.Ledger.Infrastructure.Transactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

using MassTransit;

namespace Finance.Modules.Ledger.Infrastructure;

public static class LedgerModule
{
    public static void ConfigureConsumers(IMassTransitRegistrationConfigurator configure)
    {
        configure.AddConsumer<Inbox.TenantCreatedIntegrationEventConsumer>();
    }

    public static IServiceCollection AddLedgerModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddInfrastructure(configuration);

        services.AddEndpoints(Presentation.AssemblyReference.Assembly);

        return services;
    }

    private static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<FinancialInsightsOptions>(
            configuration.GetSection(FinancialInsightsOptions.SectionName));
        services.Configure<Outbox.OutboxOptions>(
            configuration.GetSection(Outbox.OutboxOptions.SectionName));

        services.AddQuartz(options =>
            options.UseMicrosoftDependencyInjectionJobFactory());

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
