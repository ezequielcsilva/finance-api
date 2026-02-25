using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional
#pragma warning disable CA1861 // Prefer static readonly fields for repeated arrays

namespace Finance.Modules.Ledgers.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class AddGlobalBankCatalog : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "bank_id",
            schema: "ledger",
            table: "accounts",
            type: "uuid",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "banks",
            schema: "ledger",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                is_active = table.Column<bool>(type: "boolean", nullable: false),
                created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_banks", x => x.id);
            });

        migrationBuilder.InsertData(
            schema: "ledger",
            table: "banks",
            columns: new[] { "id", "code", "created_at_utc", "is_active", "name" },
            values: new object[,]
            {
                { new Guid("11111111-1111-1111-1111-111111111111"), "001", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Banco do Brasil" },
                { new Guid("22222222-2222-2222-2222-222222222222"), "104", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Caixa Economica Federal" },
                { new Guid("33333333-3333-3333-3333-333333333333"), "237", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Bradesco" },
                { new Guid("44444444-4444-4444-4444-444444444444"), "341", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Itau Unibanco" },
                { new Guid("55555555-5555-5555-5555-555555555555"), "033", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Santander" },
                { new Guid("66666666-6666-6666-6666-666666666666"), "260", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Nu Pagamentos (Nubank)" },
                { new Guid("77777777-7777-7777-7777-777777777777"), "077", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Banco Inter" }
            });

        migrationBuilder.CreateIndex(
            name: "ix_accounts_bank_id",
            schema: "ledger",
            table: "accounts",
            column: "bank_id");

        migrationBuilder.CreateIndex(
            name: "ix_banks_code",
            schema: "ledger",
            table: "banks",
            column: "code",
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "fk_accounts_banks_bank_id",
            schema: "ledger",
            table: "accounts",
            column: "bank_id",
            principalSchema: "ledger",
            principalTable: "banks",
            principalColumn: "id",
            onDelete: ReferentialAction.SetNull);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_accounts_banks_bank_id",
            schema: "ledger",
            table: "accounts");

        migrationBuilder.DropTable(
            name: "banks",
            schema: "ledger");

        migrationBuilder.DropIndex(
            name: "ix_accounts_bank_id",
            schema: "ledger",
            table: "accounts");

        migrationBuilder.DropColumn(
            name: "bank_id",
            schema: "ledger",
            table: "accounts");
    }
}
