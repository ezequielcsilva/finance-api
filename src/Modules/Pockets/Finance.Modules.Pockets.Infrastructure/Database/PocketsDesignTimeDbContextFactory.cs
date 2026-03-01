using Finance.Common.Application.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Finance.Modules.Pockets.Infrastructure.Database;

internal sealed class PocketsDesignTimeDbContextFactory : IDesignTimeDbContextFactory<PocketsDbContext>
{
    public PocketsDbContext CreateDbContext(string[] args)
    {
        string basePath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "..", "API", "Finance.Api"));
        if (!Directory.Exists(basePath))
        {
            string cwd = Directory.GetCurrentDirectory();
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
            ?? Environment.GetEnvironmentVariable("ConnectionStrings__Database")
            ?? "Host=localhost;Database=finance;Username=postgres;Password=postgres";

        var optionsBuilder = new DbContextOptionsBuilder<PocketsDbContext>();
        optionsBuilder.UseNpgsql(
            connectionString,
            npgsqlOptions => npgsqlOptions
                .MigrationsHistoryTable(Microsoft.EntityFrameworkCore.Migrations.HistoryRepository.DefaultTableName, Schemas.Pockets))
            .UseSnakeCaseNamingConvention();

        ICurrentTenant currentTenant = new DesignTimeCurrentTenant();

        return new PocketsDbContext(optionsBuilder.Options, currentTenant);
    }

    private sealed class DesignTimeCurrentTenant : ICurrentTenant
    {
        public Guid? TenantId => null;

        public Guid GetRequiredTenantId() =>
            throw new InvalidOperationException("Design-time context does not have a tenant");
    }
}
