using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Analytics.Infrastructure.Migrations;

/// <summary>
/// Garante que a coluna ledger_type existe em analytics.ledger_balance_snapshots.
/// Corrige 42703 (column l.ledger_type does not exist) em GetDashboardSummary quando
/// a migration AddLedgerTypeToLedgerBalanceSnapshot não foi aplicada no ambiente.
/// </summary>
public partial class EnsureLedgerBalanceSnapshotLedgerType : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            ALTER TABLE analytics.ledger_balance_snapshots
            ADD COLUMN IF NOT EXISTS ledger_type integer NOT NULL DEFAULT 0;
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Não remove a coluna no Down para evitar quebrar consumidores que já dependem dela.
    }
}
