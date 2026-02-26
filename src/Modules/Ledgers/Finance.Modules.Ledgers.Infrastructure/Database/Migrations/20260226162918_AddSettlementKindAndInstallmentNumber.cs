using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Ledgers.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class AddSettlementKindAndInstallmentNumber : Migration
{
    private static readonly string[] InstallmentPlanIdNumberColumns = ["installment_plan_id", "installment_number"];

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "installment_number",
            schema: "ledger",
            table: "installment_settlements",
            type: "integer",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "settlement_kind",
            schema: "ledger",
            table: "installment_settlements",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<Guid>(
            name: "transaction_id",
            schema: "ledger",
            table: "installment_settlements",
            type: "uuid",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "ix_installment_settlements_installment_plan_id_installment_num",
            schema: "ledger",
            table: "installment_settlements",
            columns: InstallmentPlanIdNumberColumns);

        migrationBuilder.Sql("""
            UPDATE ledger.installment_settlements s
            SET installment_number = rn.num
            FROM (
                SELECT id,
                       ROW_NUMBER() OVER (PARTITION BY installment_plan_id ORDER BY settled_at_utc, id) AS num
                FROM ledger.installment_settlements
                WHERE installment_number IS NULL
            ) rn
            WHERE s.id = rn.id AND s.installment_number IS NULL;
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "ix_installment_settlements_installment_plan_id_installment_num",
            schema: "ledger",
            table: "installment_settlements");

        migrationBuilder.DropColumn(
            name: "installment_number",
            schema: "ledger",
            table: "installment_settlements");

        migrationBuilder.DropColumn(
            name: "settlement_kind",
            schema: "ledger",
            table: "installment_settlements");

        migrationBuilder.DropColumn(
            name: "transaction_id",
            schema: "ledger",
            table: "installment_settlements");
    }
}
