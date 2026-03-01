using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;

namespace Finance.Modules.Budgets.Infrastructure.Database;

public sealed class BudgetsDesignTimeDbContextFactory : IDesignTimeDbContextFactory<BudgetsDbContext>
{
    public BudgetsDbContext CreateDbContext(string[] args)
    {
        IConfiguration config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<BudgetsDbContext>();
        optionsBuilder.UseNpgsql(
            config.GetConnectionString("Database") ?? "Host=localhost;Database=finance;Username=postgres;Password=postgres",
            npgsql => npgsql.MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Budgets));
        optionsBuilder.UseSnakeCaseNamingConvention();

        return new BudgetsDbContext(optionsBuilder.Options, new StubCurrentTenant());
    }

    private sealed class StubCurrentTenant : Finance.Common.Application.Tenancy.ICurrentTenant
    {
        public Guid? TenantId => Guid.Parse("22222222-2222-2222-2222-222222222222");

        public Guid GetRequiredTenantId() => TenantId!.Value;
    }
}
