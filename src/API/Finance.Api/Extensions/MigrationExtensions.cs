using Finance.Common.Infrastructure.Database;
using Finance.Modules.Attachments.Infrastructure.Database;
using Finance.Modules.Imports.Infrastructure.Database;
using Finance.Modules.Reminders.Infrastructure.Database;
using Finance.Modules.Reporting.Infrastructure.Database;
using Finance.Modules.Cash.Infrastructure.Database;
using Finance.Modules.CreditCards.Infrastructure.Database;
using Finance.Modules.Pockets.Infrastructure.Database;
using Finance.Modules.Taxonomy.Infrastructure.Database;
using Finance.Modules.Tenancy.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Api.Extensions;

internal static class MigrationExtensions
{
    public static void ApplyMigrations(this IApplicationBuilder app)
    {
        using IServiceScope scope = app.ApplicationServices.CreateScope();

        ApplyMigration<TenancyDbContext>(scope);
        ApplyMigration<CashDbContext>(scope);
        ApplyMigration<CreditCardsDbContext>(scope);
        ApplyMigration<TaxonomyDbContext>(scope);
        ApplyMigration<PocketsDbContext>(scope);
        ApplyMigration<ReportingDbContext>(scope);
        ApplyMigration<AttachmentsDbContext>(scope);
        ApplyMigration<ImportsDbContext>(scope);
        ApplyMigration<RemindersDbContext>(scope);
        ApplyMigration<EventLogDbContext>(scope);
    }

    private static void ApplyMigration<TDbContext>(IServiceScope scope)
        where TDbContext : DbContext
    {
        using TDbContext context = scope.ServiceProvider.GetRequiredService<TDbContext>();

        // IntegrationTest usa Migrate para garantir schema completo (outbox, inbox, etc.)
        context.Database.Migrate();
    }
}
