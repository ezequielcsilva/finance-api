using Finance.Common.Infrastructure.Database;
using Finance.Modules.Analytics.Infrastructure.Database;
using Finance.Modules.Ledger.Infrastructure.Database;
using Finance.Modules.Tenancy.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Extensions;

internal static class MigrationExtensions
{
    public static void ApplyMigrations(this IApplicationBuilder app)
    {
        using IServiceScope scope = app.ApplicationServices.CreateScope();

        ApplyMigration<TenancyDbContext>(scope);
        ApplyMigration<LedgerDbContext>(scope);
        ApplyMigration<AnalyticsDbContext>(scope);
        ApplyMigration<EventLogDbContext>(scope);
    }

    private static void ApplyMigration<TDbContext>(IServiceScope scope)
        where TDbContext : DbContext
    {
        using TDbContext context = scope.ServiceProvider.GetRequiredService<TDbContext>();

        context.Database.Migrate();
    }
}
