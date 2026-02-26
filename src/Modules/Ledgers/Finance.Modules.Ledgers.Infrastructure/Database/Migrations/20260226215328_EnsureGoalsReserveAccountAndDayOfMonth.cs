using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Ledgers.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class EnsureGoalsReserveAccountAndDayOfMonth : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            ALTER TABLE ledger.goals
            ADD COLUMN IF NOT EXISTS reserve_account_id uuid NULL;
            """);
        migrationBuilder.Sql("""
            ALTER TABLE ledger.goals
            ADD COLUMN IF NOT EXISTS day_of_month integer NULL;
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Não remove as colunas para não quebrar consumidores que já as utilizam.
    }
}
