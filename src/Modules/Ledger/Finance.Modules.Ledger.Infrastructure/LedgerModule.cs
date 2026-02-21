using Finance.Common.Presentation.Endpoints;
using Finance.Modules.Ledger.Application.Abstractions.Data;
using Finance.Modules.Ledger.Application.Accounts.CreateAccount;
using Finance.Modules.Ledger.Application.Ledgers.CreateLedger;
using Finance.Modules.Ledger.Application.Transactions.CreateTransaction;
using Finance.Modules.Ledger.Application.Transactions.UpdateTransactionCategory;
using Finance.Modules.Ledger.Application.Transfers.CreateTransferPjToPf;
using Finance.Modules.Ledger.Application.Categories;
using Finance.Modules.Ledger.Application.Categories.CreateCategory;
using Finance.Modules.Ledger.Application.Categories.GetCategories;
using Finance.Modules.Ledger.Application.Categories.UpdateCategory;
using Finance.Modules.Ledger.Infrastructure.Accounts;
using Finance.Modules.Ledger.Infrastructure.Categories;
using Finance.Modules.Ledger.Infrastructure.Database;
using Finance.Modules.Ledger.Infrastructure.Ledgers;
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

        services.AddScoped<ICreateLedgerHandler, CreateLedgerHandler>();
        services.AddScoped<ICreateAccountHandler, CreateAccountHandler>();
        services.AddScoped<ICreateTransactionHandler, CreateTransactionHandler>();
        services.AddScoped<IUpdateTransactionCategoryHandler, UpdateTransactionCategoryHandler>();
        services.AddScoped<ICreateTransferPjToPfHandler, CreateTransferPjToPfHandler>();
        services.AddScoped<IGetCategoriesHandler, GetCategoriesHandler>();
        services.AddScoped<ICreateCategoryHandler, CreateCategoryHandler>();
        services.AddScoped<IUpdateCategoryHandler, UpdateCategoryHandler>();
    }
}
