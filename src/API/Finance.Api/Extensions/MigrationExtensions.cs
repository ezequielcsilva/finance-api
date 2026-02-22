using Finance.Common.Infrastructure.Database;
using Finance.Modules.Analytics.Infrastructure.Database;
using Finance.Modules.Ledgers.Infrastructure.Database;
using Finance.Modules.Receivables.Infrastructure.Database;
using Finance.Modules.Tenants.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;

namespace Finance.Api.Extensions;

internal static class MigrationExtensions
{
    public static void ApplyMigrations(this IApplicationBuilder app)
    {
        using IServiceScope scope = app.ApplicationServices.CreateScope();
        IHostEnvironment? env = scope.ServiceProvider.GetService<IHostEnvironment>();

        ApplyMigration<TenancyDbContext>(scope, env);
        ApplyMigration<LedgerDbContext>(scope, env);
        ApplyMigration<AnalyticsDbContext>(scope, env);
        ApplyMigration<ReceivablesDbContext>(scope, env);
        ApplyMigration<EventLogDbContext>(scope, env);
    }

    private static void ApplyMigration<TDbContext>(IServiceScope scope, IHostEnvironment? env)
        where TDbContext : DbContext
    {
        using TDbContext context = scope.ServiceProvider.GetRequiredService<TDbContext>();

        // IntegrationTest usa EnsureCreated para evitar pending model changes em testes
        if (env?.EnvironmentName == "IntegrationTest")
        {
            context.Database.EnsureCreated();
        }
        else
        {
            context.Database.Migrate();
        }
    }
}
