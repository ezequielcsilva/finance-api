using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Ledgers.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class FixInstallmentPlanInfinityDates : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            UPDATE ledger.installment_plans
            SET purchase_date = (created_at_utc AT TIME ZONE 'UTC')::date
            WHERE purchase_date = '-infinity'::date
            """);

        migrationBuilder.Sql("""
            UPDATE ledger.installment_plans
            SET first_installment_date = purchase_date
            WHERE first_installment_date = '-infinity'::date
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // No revert - data fix migration
    }
}
