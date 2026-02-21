using Finance.Common.Presentation.Endpoints;
using Finance.Modules.Ledger.Application.Abstractions.Data;
using Finance.Modules.Ledger.Application.Accounts.CreateAccount;
using Finance.Modules.Ledger.Application.Accounts.CreateCreditCardAccount;
using Finance.Modules.Ledger.Application.Bills;
using Finance.Modules.Ledger.Application.Bills.CreateBill;
using Finance.Modules.Ledger.Application.Bills.GetBills;
using Finance.Modules.Ledger.Application.Categories;
using Finance.Modules.Ledger.Application.Categories.CreateCategory;
using Finance.Modules.Ledger.Application.Categories.GetCategories;
using Finance.Modules.Ledger.Application.Categories.UpdateCategory;
using Finance.Modules.Ledger.Application.CreditCards.PayCreditCard;
using Finance.Modules.Ledger.Application.Ledgers.CreateLedger;
using Finance.Modules.Ledger.Application.PlannedTransactions;
using Finance.Modules.Ledger.Application.PlannedTransactions.GenerateMonth;
using Finance.Modules.Ledger.Application.PlannedTransactions.GetPlannedTransactions;
using Finance.Modules.Ledger.Application.Transactions.CreateTransaction;
using Finance.Modules.Ledger.Application.Transactions.UpdateTransactionCategory;
using Finance.Modules.Ledger.Application.FinancialInsights;
using Finance.Modules.Ledger.Application.FinancialInsights.GenerateAdvice;
using Finance.Modules.Ledger.Application.FinancialInsights.GetAlerts;
using Finance.Modules.Ledger.Application.Goals;
using Finance.Modules.Ledger.Application.Goals.CreateGoal;
using Finance.Modules.Ledger.Application.Goals.GetGoals;
using Finance.Modules.Ledger.Application.Goals.UpdateGoal;
using Finance.Modules.Ledger.Application.TransferPlans;
using Finance.Modules.Ledger.Application.TransferPlans.CreateTransferPlan;
using Finance.Modules.Ledger.Application.TransferPlans.GetTransferPlans;
using Finance.Modules.Ledger.Application.Transfers.CreateTransferPjToPf;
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

namespace Finance.Modules.Ledger.Infrastructure;

public static class LedgerModule
{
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

        services.AddDbContext<LedgerDbContext>((sp, options) =>
            options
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

        services.AddScoped<ICreateLedgerHandler, CreateLedgerHandler>();
        services.AddScoped<ICreateAccountHandler, CreateAccountHandler>();
        services.AddScoped<ICreateCreditCardAccountHandler, CreateCreditCardAccountHandler>();
        services.AddScoped<ICreateTransactionHandler, CreateTransactionHandler>();
        services.AddScoped<IUpdateTransactionCategoryHandler, UpdateTransactionCategoryHandler>();
        services.AddScoped<ICreateTransferPjToPfHandler, CreateTransferPjToPfHandler>();
        services.AddScoped<IGetCategoriesHandler, GetCategoriesHandler>();
        services.AddScoped<ICreateCategoryHandler, CreateCategoryHandler>();
        services.AddScoped<IUpdateCategoryHandler, UpdateCategoryHandler>();
        services.AddScoped<ICreateBillHandler, CreateBillHandler>();
        services.AddScoped<IGetBillsHandler, GetBillsHandler>();
        services.AddScoped<ICreateTransferPlanHandler, CreateTransferPlanHandler>();
        services.AddScoped<IGetTransferPlansHandler, GetTransferPlansHandler>();
        services.AddScoped<IGenerateMonthHandler, GenerateMonthHandler>();
        services.AddScoped<IGetPlannedTransactionsHandler, GetPlannedTransactionsHandler>();
        services.AddScoped<IPayCreditCardHandler, PayCreditCardHandler>();
        services.AddScoped<ICreateGoalHandler, CreateGoalHandler>();
        services.AddScoped<IUpdateGoalHandler, UpdateGoalHandler>();
        services.AddScoped<IGetGoalsHandler, GetGoalsHandler>();
        services.AddScoped<IGetAlertsHandler, GetAlertsHandler>();
        services.AddScoped<IGenerateAdviceHandler, GenerateAdviceHandler>();
    }
}
