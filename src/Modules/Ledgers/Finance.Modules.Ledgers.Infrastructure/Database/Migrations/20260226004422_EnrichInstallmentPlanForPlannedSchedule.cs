using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1861

namespace Finance.Modules.Ledgers.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class EnrichInstallmentPlanForPlannedSchedule : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "category_id",
            schema: "ledger",
            table: "installment_plans",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "description",
            schema: "ledger",
            table: "installment_plans",
            type: "character varying(200)",
            maxLength: 200,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<DateTime>(
            name: "first_installment_date",
            schema: "ledger",
            table: "installment_plans",
            type: "date",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.AddColumn<int>(
            name: "kind",
            schema: "ledger",
            table: "installment_plans",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<Guid>(
            name: "ledger_id",
            schema: "ledger",
            table: "installment_plans",
            type: "uuid",
            nullable: false,
            defaultValue: Guid.Empty);

        migrationBuilder.AddColumn<DateTime>(
            name: "purchase_date",
            schema: "ledger",
            table: "installment_plans",
            type: "date",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.Sql(
            """
            UPDATE ledger.installment_plans ip
            SET
                ledger_id = a.ledger_id,
                purchase_date = COALESCE((ip.created_at_utc AT TIME ZONE 'UTC')::date, CURRENT_DATE),
                first_installment_date = COALESCE((ip.created_at_utc AT TIME ZONE 'UTC')::date, CURRENT_DATE),
                description = CASE
                    WHEN COALESCE(ip.description, '') = '' THEN 'Plano parcelado'
                    ELSE ip.description
                END,
                kind = CASE
                    WHEN a.account_type = 1 THEN 0
                    ELSE 1
                END
            FROM ledger.accounts a
            WHERE a.id = ip.account_id;
            """);

        migrationBuilder.Sql(
            """
            ALTER TABLE ledger.installment_plans ALTER COLUMN ledger_id DROP DEFAULT;
            ALTER TABLE ledger.installment_plans ALTER COLUMN purchase_date DROP DEFAULT;
            ALTER TABLE ledger.installment_plans ALTER COLUMN first_installment_date DROP DEFAULT;
            ALTER TABLE ledger.installment_plans ALTER COLUMN description DROP DEFAULT;
            ALTER TABLE ledger.installment_plans ALTER COLUMN kind DROP DEFAULT;
            """);

        migrationBuilder.CreateIndex(
            name: "ix_installment_plans_category_id",
            schema: "ledger",
            table: "installment_plans",
            column: "category_id");

        migrationBuilder.CreateIndex(
            name: "ix_installment_plans_ledger_id",
            schema: "ledger",
            table: "installment_plans",
            column: "ledger_id");

        migrationBuilder.CreateIndex(
            name: "ix_installment_plans_tenant_id_ledger_id_first_installment_date",
            schema: "ledger",
            table: "installment_plans",
            columns: ["tenant_id", "ledger_id", "first_installment_date"]);

        migrationBuilder.AddForeignKey(
            name: "fk_installment_plans_categories_category_id",
            schema: "ledger",
            table: "installment_plans",
            column: "category_id",
            principalSchema: "ledger",
            principalTable: "categories",
            principalColumn: "id",
            onDelete: ReferentialAction.SetNull);

        migrationBuilder.AddForeignKey(
            name: "fk_installment_plans_ledgers_ledger_id",
            schema: "ledger",
            table: "installment_plans",
            column: "ledger_id",
            principalSchema: "ledger",
            principalTable: "ledgers",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_installment_plans_categories_category_id",
            schema: "ledger",
            table: "installment_plans");

        migrationBuilder.DropForeignKey(
            name: "fk_installment_plans_ledgers_ledger_id",
            schema: "ledger",
            table: "installment_plans");

        migrationBuilder.DropIndex(
            name: "ix_installment_plans_category_id",
            schema: "ledger",
            table: "installment_plans");

        migrationBuilder.DropIndex(
            name: "ix_installment_plans_ledger_id",
            schema: "ledger",
            table: "installment_plans");

        migrationBuilder.DropIndex(
            name: "ix_installment_plans_tenant_id_ledger_id_first_installment_date",
            schema: "ledger",
            table: "installment_plans");

        migrationBuilder.DropColumn(
            name: "category_id",
            schema: "ledger",
            table: "installment_plans");

        migrationBuilder.DropColumn(
            name: "description",
            schema: "ledger",
            table: "installment_plans");

        migrationBuilder.DropColumn(
            name: "first_installment_date",
            schema: "ledger",
            table: "installment_plans");

        migrationBuilder.DropColumn(
            name: "kind",
            schema: "ledger",
            table: "installment_plans");

        migrationBuilder.DropColumn(
            name: "ledger_id",
            schema: "ledger",
            table: "installment_plans");

        migrationBuilder.DropColumn(
            name: "purchase_date",
            schema: "ledger",
            table: "installment_plans");
    }
}
