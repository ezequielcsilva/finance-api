using Finance.Common.Application.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Finance.Modules.Ledgers.Infrastructure.Database;

internal sealed class LedgerDesignTimeDbContextFactory : IDesignTimeDbContextFactory<LedgerDbContext>
{
    public LedgerDbContext CreateDbContext(string[] args)
    {
        // Resolve API project path: from Infrastructure bin/Debug/net10.0 go up to src then API/Finance.Api
        string basePath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "..", "API", "Finance.Api"));
        if (!Directory.Exists(basePath))
        {
            string cwd = Directory.GetCurrentDirectory();
            // When dotnet ef runs with --startup-project, current dir is often the API project
            basePath = File.Exists(Path.Combine(cwd, "appsettings.json"))
                ? cwd
                : Path.Combine(cwd, "src", "API", "Finance.Api");
        }

        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        string connectionString = configuration.GetConnectionString("Database")
            ?? "Host=localhost;Database=finance;Username=postgres;Password=postgres";

        var optionsBuilder = new DbContextOptionsBuilder<LedgerDbContext>();
        optionsBuilder.UseNpgsql(
            connectionString,
            npgsqlOptions => npgsqlOptions
                .MigrationsHistoryTable(Microsoft.EntityFrameworkCore.Migrations.HistoryRepository.DefaultTableName, Schemas.Ledger))
            .UseSnakeCaseNamingConvention();

        ICurrentTenant currentTenant = new DesignTimeCurrentTenant();

        return new LedgerDbContext(optionsBuilder.Options, currentTenant);
    }

    private sealed class DesignTimeCurrentTenant : ICurrentTenant
    {
        public Guid? TenantId => null;

        public Guid GetRequiredTenantId() =>
            throw new InvalidOperationException("Design-time context does not have a tenant");
    }
}
