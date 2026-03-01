using Finance.Common.Presentation.Endpoints;
using Finance.Modules.Budgets.Application.Abstractions.Data;
using Finance.Modules.Budgets.Application.BudgetTemplates;
using Finance.Modules.Budgets.Application.CategoryBudgets;
using Finance.Modules.Budgets.Infrastructure.BudgetTemplates;
using Finance.Modules.Budgets.Infrastructure.CategoryBudgets;
using Finance.Modules.Budgets.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Modules.Budgets.Infrastructure;

public static class BudgetsModule
{
    public static IServiceCollection AddBudgetsModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<BudgetsDbContext>(options =>
            options
                .UseNpgsql(
                    configuration.GetConnectionString("Database"),
                    npgsqlOptions => npgsqlOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Database.Schemas.Budgets))
                .UseSnakeCaseNamingConvention());

        services.AddScoped<Finance.Modules.Budgets.Application.Abstractions.Data.IUnitOfWork>(sp =>
            sp.GetRequiredService<BudgetsDbContext>());
        services.AddScoped<ICategoryBudgetRepository, CategoryBudgetRepository>();
        services.AddScoped<IBudgetTemplateRepository, BudgetTemplateRepository>();

        services.AddEndpoints(Finance.Modules.Budgets.Presentation.AssemblyReference.Assembly);

        return services;
    }
}
