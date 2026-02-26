using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Analytics.Infrastructure.Migrations;

/// <inheritdoc />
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
        // Não remove a coluna para não quebrar consumidores que já a utilizam.
    }
}
