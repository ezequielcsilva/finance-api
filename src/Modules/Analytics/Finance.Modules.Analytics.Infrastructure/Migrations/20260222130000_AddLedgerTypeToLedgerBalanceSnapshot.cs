using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Analytics.Infrastructure.Migrations;

/// <inheritdoc />
public partial class AddLedgerTypeToLedgerBalanceSnapshot : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "ledger_type",
            schema: "analytics",
            table: "ledger_balance_snapshots",
            type: "integer",
            nullable: false,
            defaultValue: 0);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "ledger_type",
            schema: "analytics",
            table: "ledger_balance_snapshots");
    }
}
