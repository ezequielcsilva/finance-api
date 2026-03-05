using System.Reflection;
using Finance.Modules.Cash.Application.PocketTransfers;
using Finance.Modules.Cash.Infrastructure.Inbox;
using Finance.Modules.Cash.Infrastructure.Outbox;
using Finance.Modules.Imports.IntegrationEvents;
using Finance.Common.Application.Cash;
using Finance.Common.Application.EventBus;
using Finance.Common.Application.Messaging;
using Finance.Common.Infrastructure.Outbox;
using Finance.Common.Presentation.Endpoints;
using Finance.Modules.Cash.Application.Abstractions.Data;
using Finance.Modules.Cash.Application.Accounts.GetAccount;
using Finance.Modules.Cash.Application.Accounts.GetAccounts;
using Finance.Modules.Cash.Application.Banks;
using Finance.Modules.Cash.Application.Transactions.CreateTransaction;
using Finance.Modules.Cash.Infrastructure.Accounts;
using Finance.Modules.Cash.Infrastructure.Banks;
using Finance.Modules.Cash.Infrastructure.Database;
using Finance.Modules.Cash.Infrastructure.LedgerPeriods;
using Finance.Modules.Cash.Infrastructure.Ledgers;
using Finance.Modules.Cash.Infrastructure.Transactions;
using Finance.Modules.Cash.Application.RecurringRules;
using Finance.Modules.Cash.IntegrationEvents;
using Finance.Modules.Cash.Infrastructure.PocketTransfers;
using Finance.Modules.Cash.Infrastructure.Recurring;
using Finance.Modules.Cash.Infrastructure.Validation;
using Finance.Common.Application.Validation;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace Finance.Modules.Cash.Infrastructure;

public static class CashModule
{
    public static void ConfigureConsumers(IBusRegistrationConfigurator configure)
    {
        configure.AddConsumer<Inbox.IntegrationEventConsumer<Finance.Modules.CreditCards.IntegrationEvents.PaymentCreatedIntegrationEvent>>();
        configure.AddConsumer<Inbox.IntegrationEventConsumer<Finance.Modules.Pockets.IntegrationEvents.DepositRequestedIntegrationEvent>>();
        configure.AddConsumer<Inbox.IntegrationEventConsumer<Finance.Modules.Pockets.IntegrationEvents.WithdrawRequestedIntegrationEvent>>();
        configure.AddConsumer<Inbox.IntegrationEventConsumer<ImportsConfirmedIntegrationEvent>>();
        configure.AddConsumer<Inbox.IntegrationEventConsumer<Finance.Modules.Tenancy.IntegrationEvents.TenantCreatedIntegrationEvent>>();
        configure.AddConsumer<Inbox.IntegrationEventConsumer<Finance.Modules.Tenancy.IntegrationEvents.SubscriptionPlanUpgradedIntegrationEvent>>();
    }

    public static IServiceCollection AddCashModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<CashOutboxOptions>(configuration.GetSection(CashOutboxOptions.SectionName));
        services.Configure<InboxOptions>(configuration.GetSection(InboxOptions.SectionName));

        services.AddScoped<ICashInboxProcessor, CashInboxProcessor>();

        services.AddQuartz();
        services.ConfigureOptions<ConfigureProcessCashOutboxJob>();
        services.ConfigureOptions<ConfigureProcessInboxJob>();
        services.ConfigureOptions<ConfigureProcessRecurringRulesJob>();
        services.AddQuartzHostedService(options => options.WaitForJobsToComplete = true);

        services.AddDomainEventHandlers(Finance.Modules.Cash.Application.AssemblyReference.Assembly);
        services.AddIntegrationEventHandlers(Finance.Modules.Cash.Presentation.AssemblyReference.Assembly);

        services.AddDbContext<CashDbContext>((sp, options) =>
            options
                .AddInterceptors(sp.GetRequiredService<InsertOutboxMessagesInterceptor>())
                .UseNpgsql(
                    configuration.GetConnectionString("Database"),
                    npgsqlOptions => npgsqlOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Database.Schemas.Cash))
                .UseSnakeCaseNamingConvention());

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<CashDbContext>());
        services.AddScoped<ILedgerRepository, LedgerRepository>();
        services.AddScoped<ICashLedgerProvisioningService, CashLedgerProvisioningService>();
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<IBankRepository, BankRepository>();
        services.AddScoped<IBankSeeder, BankSeeder>();
        services.AddScoped<ITransactionRepository, TransactionRepository>();
        services.AddScoped<ILedgerPeriodRepository, LedgerPeriodRepository>();
        services.AddScoped<IAccountWithBalanceReader, AccountWithBalanceReader>();
        services.AddScoped<IAccountDetailReader, AccountDetailReader>();
        services.AddScoped<Finance.Modules.Pockets.Application.Pockets.ICreatePocketAccountService, CreatePocketAccountService>();
        services.AddScoped<IAccountExistenceValidator, AccountExistenceValidator>();
        services.AddScoped<ILedgerExistenceValidator, LedgerExistenceValidator>();
        services.AddScoped<IBankExistenceValidator, BankExistenceValidator>();
        services.AddScoped<Finance.Common.Application.Validation.ITransactionExistenceValidator, Validation.TransactionExistenceValidator>();
        services.AddScoped<Finance.Modules.Pockets.Application.Pockets.IAccountBalanceReader, AccountBalanceReader>();
        services.AddScoped<Finance.Modules.Pockets.Application.Pockets.IAccountTransactionsReader, AccountTransactionsReader>();
        services.AddScoped<ICashIdempotencyKeyStore, CashIdempotencyKeyStore>();
        services.AddScoped<IRecurringRuleRepository, RecurringRuleRepository>();
        services.AddScoped<IRecurringRuleProcessor, AccountRecurringRuleProcessor>();
        services.AddScoped<IRecurringRuleProjectionReader, RecurringRuleProjectionReader>();
        services.AddScoped<ITransactionReader, TransactionReader>();
        services.AddScoped<IRecurringOccurrenceReader, RecurringOccurrenceReader>();

        services.AddEndpoints(Finance.Modules.Cash.Presentation.AssemblyReference.Assembly);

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

            Type closedIdempotentHandler = typeof(CashIdempotentDomainEventHandler<>).MakeGenericType(domainEvent);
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
}
