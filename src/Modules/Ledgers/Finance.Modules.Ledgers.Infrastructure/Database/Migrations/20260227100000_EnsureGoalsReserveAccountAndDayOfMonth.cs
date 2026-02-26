using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Ledgers.Infrastructure.Database.Migrations;

/// <summary>
/// Garante que as colunas reserve_account_id e day_of_month existem em ledger.goals.
/// Corrige 42703 (column g.reserve_account_id does not exist) em GetAccountsQuery quando
/// a migration AddGoalReserveAccountAndDayOfMonth não foi aplicada no ambiente.
/// </summary>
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
        // Não remove as colunas no Down para não quebrar consumidores que já as utilizam.
    }
}
