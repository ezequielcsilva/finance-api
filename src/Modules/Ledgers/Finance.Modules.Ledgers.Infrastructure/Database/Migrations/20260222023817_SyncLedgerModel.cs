using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Ledgers.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class SyncLedgerModel : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_accounts_ledgers_ledger_id",
            schema: "ledger",
            table: "accounts");

        migrationBuilder.DropForeignKey(
            name: "fk_bills_accounts_payment_account_id",
            schema: "ledger",
            table: "bills");

        migrationBuilder.DropForeignKey(
            name: "fk_installment_settlements_installment_plans_installment_plan_id",
            schema: "ledger",
            table: "installment_settlements");

        migrationBuilder.DropForeignKey(
            name: "fk_transactions_accounts_account_id",
            schema: "ledger",
            table: "transactions");

        migrationBuilder.DropIndex(
            name: "ix_transactions_account_id",
            schema: "ledger",
            table: "transactions");

        migrationBuilder.DropIndex(
            name: "ix_bills_payment_account_id",
            schema: "ledger",
            table: "bills");

        migrationBuilder.DropIndex(
            name: "ix_accounts_ledger_id",
            schema: "ledger",
            table: "accounts");

        migrationBuilder.RenameIndex(
            name: "ix_planned_transactions_tenant_id_source_type_source_id_planned_date",
            schema: "ledger",
            table: "planned_transactions",
            newName: "ix_planned_transactions_tenant_id_source_type_source_id_planne");

        migrationBuilder.AlterColumn<DateTime>(
            name: "planned_date",
            schema: "ledger",
            table: "planned_transactions",
            type: "timestamp with time zone",
            nullable: false,
            oldClrType: typeof(DateOnly),
            oldType: "date");

        migrationBuilder.AlterColumn<string>(
            name: "response_summary",
            schema: "ledger",
            table: "ai_advice_logs",
            type: "character varying(2000)",
            maxLength: 2000,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "character varying(2000)",
            oldMaxLength: 2000,
            oldNullable: true);

        migrationBuilder.CreateTable(
            name: "inbox_messages",
            schema: "ledger",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                type = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                content = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                occurred_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                processed_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                error = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_inbox_messages", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "outbox_messages",
            schema: "ledger",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                type = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                content = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                occurred_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                processed_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                error = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_outbox_messages", x => x.id);
            });

        migrationBuilder.AddForeignKey(
            name: "fk_installment_settlements_installment_plans_installment_plan_",
            schema: "ledger",
            table: "installment_settlements",
            column: "installment_plan_id",
            principalSchema: "ledger",
            principalTable: "installment_plans",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_installment_settlements_installment_plans_installment_plan_",
            schema: "ledger",
            table: "installment_settlements");

        migrationBuilder.DropTable(
            name: "inbox_messages",
            schema: "ledger");

        migrationBuilder.DropTable(
            name: "outbox_messages",
            schema: "ledger");

        migrationBuilder.RenameIndex(
            name: "ix_planned_transactions_tenant_id_source_type_source_id_planne",
            schema: "ledger",
            table: "planned_transactions",
            newName: "ix_planned_transactions_tenant_id_source_type_source_id_planned_date");

        migrationBuilder.AlterColumn<DateOnly>(
            name: "planned_date",
            schema: "ledger",
            table: "planned_transactions",
            type: "date",
            nullable: false,
            oldClrType: typeof(DateTime),
            oldType: "timestamp with time zone");

        migrationBuilder.AlterColumn<string>(
            name: "response_summary",
            schema: "ledger",
            table: "ai_advice_logs",
            type: "character varying(2000)",
            maxLength: 2000,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "character varying(2000)",
            oldMaxLength: 2000);

        migrationBuilder.CreateIndex(
            name: "ix_transactions_account_id",
            schema: "ledger",
            table: "transactions",
            column: "account_id");

        migrationBuilder.CreateIndex(
            name: "ix_bills_payment_account_id",
            schema: "ledger",
            table: "bills",
            column: "payment_account_id");

        migrationBuilder.CreateIndex(
            name: "ix_accounts_ledger_id",
            schema: "ledger",
            table: "accounts",
            column: "ledger_id");

        migrationBuilder.AddForeignKey(
            name: "fk_accounts_ledgers_ledger_id",
            schema: "ledger",
            table: "accounts",
            column: "ledger_id",
            principalSchema: "ledger",
            principalTable: "ledgers",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "fk_bills_accounts_payment_account_id",
            schema: "ledger",
            table: "bills",
            column: "payment_account_id",
            principalSchema: "ledger",
            principalTable: "accounts",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "fk_installment_settlements_installment_plans_installment_plan_id",
            schema: "ledger",
            table: "installment_settlements",
            column: "installment_plan_id",
            principalSchema: "ledger",
            principalTable: "installment_plans",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "fk_transactions_accounts_account_id",
            schema: "ledger",
            table: "transactions",
            column: "account_id",
            principalSchema: "ledger",
            principalTable: "accounts",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);
    }
}
