using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Budgets.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialBudgets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "budgets");

            migrationBuilder.CreateTable(
                name: "budget_templates",
                schema: "budgets",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ledger_id = table.Column<Guid>(type: "uuid", nullable: true),
                    category_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(14,2)", precision: 14, scale: 2, nullable: false),
                    currency_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    recurrence_type = table.Column<int>(type: "integer", nullable: false),
                    start_year = table.Column<int>(type: "integer", nullable: false),
                    start_month = table.Column<int>(type: "integer", nullable: false),
                    end_year = table.Column<int>(type: "integer", nullable: true),
                    end_month = table.Column<int>(type: "integer", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_budget_templates", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "category_budgets",
                schema: "budgets",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ledger_id = table.Column<Guid>(type: "uuid", nullable: true),
                    category_id = table.Column<Guid>(type: "uuid", nullable: false),
                    period_year = table.Column<int>(type: "integer", nullable: false),
                    period_month = table.Column<int>(type: "integer", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(14,2)", precision: 14, scale: 2, nullable: false),
                    currency_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    notes = table.Column<string>(type: "text", nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_category_budgets", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_budget_templates_tenant_id_ledger_id_is_active",
                schema: "budgets",
                table: "budget_templates",
                columns: new[] { "tenant_id", "ledger_id", "is_active" });

            migrationBuilder.CreateIndex(
                name: "ix_category_budgets_tenant_id_category_id_period_year_period_m",
                schema: "budgets",
                table: "category_budgets",
                columns: new[] { "tenant_id", "category_id", "period_year", "period_month" },
                unique: true,
                filter: "ledger_id IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_category_budgets_tenant_id_ledger_id_category_id_period_yea",
                schema: "budgets",
                table: "category_budgets",
                columns: new[] { "tenant_id", "ledger_id", "category_id", "period_year", "period_month" },
                unique: true,
                filter: "ledger_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_category_budgets_tenant_id_ledger_id_period_year_period_mon",
                schema: "budgets",
                table: "category_budgets",
                columns: new[] { "tenant_id", "ledger_id", "period_year", "period_month" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "budget_templates",
                schema: "budgets");

            migrationBuilder.DropTable(
                name: "category_budgets",
                schema: "budgets");
        }
    }
}
