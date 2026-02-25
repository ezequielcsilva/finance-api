using Finance.Modules.Ledgers.Infrastructure.Database;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Ledgers.Infrastructure.Database.Migrations;

/// <inheritdoc />
[DbContext(typeof(LedgerDbContext))]
[Migration("20260224200500_AddAccountAgency")]
public partial class AddAccountAgency : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "agency",
            schema: "ledger",
            table: "accounts",
            type: "character varying(20)",
            maxLength: 20,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "bank",
            schema: "ledger",
            table: "accounts",
            type: "character varying(100)",
            maxLength: 100,
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "agency",
            schema: "ledger",
            table: "accounts");

        migrationBuilder.DropColumn(
            name: "bank",
            schema: "ledger",
            table: "accounts");
    }
}
