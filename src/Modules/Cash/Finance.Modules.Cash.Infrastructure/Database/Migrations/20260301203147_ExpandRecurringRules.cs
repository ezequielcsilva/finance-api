using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Cash.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class ExpandRecurringRules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "account_id",
                schema: "cash_recurring",
                table: "recurring_rules",
                type: "uuid",
                nullable: false,
                defaultValue: Guid.Empty);

            migrationBuilder.AddColumn<decimal>(
                name: "amount",
                schema: "cash_recurring",
                table: "recurring_rules",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<Guid>(
                name: "category_id",
                schema: "cash_recurring",
                table: "recurring_rules",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "day_of_month",
                schema: "cash_recurring",
                table: "recurring_rules",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "day_of_week",
                schema: "cash_recurring",
                table: "recurring_rules",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "description",
                schema: "cash_recurring",
                table: "recurring_rules",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "end_date_utc",
                schema: "cash_recurring",
                table: "recurring_rules",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "frequency",
                schema: "cash_recurring",
                table: "recurring_rules",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "is_active",
                schema: "cash_recurring",
                table: "recurring_rules",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "month_of_year",
                schema: "cash_recurring",
                table: "recurring_rules",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "next_occurrence_utc",
                schema: "cash_recurring",
                table: "recurring_rules",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "notes",
                schema: "cash_recurring",
                table: "recurring_rules",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "start_date_utc",
                schema: "cash_recurring",
                table: "recurring_rules",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "ix_recurring_rules_tenant_next",
                schema: "cash_recurring",
                table: "recurring_rules",
                columns: new[] { "tenant_id", "next_occurrence_utc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_recurring_rules_tenant_next",
                schema: "cash_recurring",
                table: "recurring_rules");

            migrationBuilder.DropColumn(
                name: "account_id",
                schema: "cash_recurring",
                table: "recurring_rules");

            migrationBuilder.DropColumn(
                name: "amount",
                schema: "cash_recurring",
                table: "recurring_rules");

            migrationBuilder.DropColumn(
                name: "category_id",
                schema: "cash_recurring",
                table: "recurring_rules");

            migrationBuilder.DropColumn(
                name: "day_of_month",
                schema: "cash_recurring",
                table: "recurring_rules");

            migrationBuilder.DropColumn(
                name: "day_of_week",
                schema: "cash_recurring",
                table: "recurring_rules");

            migrationBuilder.DropColumn(
                name: "description",
                schema: "cash_recurring",
                table: "recurring_rules");

            migrationBuilder.DropColumn(
                name: "end_date_utc",
                schema: "cash_recurring",
                table: "recurring_rules");

            migrationBuilder.DropColumn(
                name: "frequency",
                schema: "cash_recurring",
                table: "recurring_rules");

            migrationBuilder.DropColumn(
                name: "is_active",
                schema: "cash_recurring",
                table: "recurring_rules");

            migrationBuilder.DropColumn(
                name: "month_of_year",
                schema: "cash_recurring",
                table: "recurring_rules");

            migrationBuilder.DropColumn(
                name: "next_occurrence_utc",
                schema: "cash_recurring",
                table: "recurring_rules");

            migrationBuilder.DropColumn(
                name: "notes",
                schema: "cash_recurring",
                table: "recurring_rules");

            migrationBuilder.DropColumn(
                name: "start_date_utc",
                schema: "cash_recurring",
                table: "recurring_rules");
        }
    }
}
