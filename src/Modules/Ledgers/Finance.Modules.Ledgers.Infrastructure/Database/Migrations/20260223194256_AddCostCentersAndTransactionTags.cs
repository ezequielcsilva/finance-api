using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Ledgers.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class AddCostCentersAndTransactionTags : Migration
{
    private static readonly string[] CostCenterIndexColumns = ["tenant_id", "code"];

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
            migrationBuilder.AddColumn<Guid>(
                name: "cost_center_id",
                schema: "ledger",
                table: "transactions",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "tags",
                schema: "ledger",
                table: "transactions",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "cost_centers",
                schema: "ledger",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cost_centers", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_transactions_cost_center_id",
                schema: "ledger",
                table: "transactions",
                column: "cost_center_id");

            migrationBuilder.CreateIndex(
                name: "ix_cost_centers_tenant_id_code",
                schema: "ledger",
                table: "cost_centers",
                columns: CostCenterIndexColumns,
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "fk_transactions_cost_centers_cost_center_id",
                schema: "ledger",
                table: "transactions",
                column: "cost_center_id",
                principalSchema: "ledger",
                principalTable: "cost_centers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
            migrationBuilder.DropForeignKey(
                name: "fk_transactions_cost_centers_cost_center_id",
                schema: "ledger",
                table: "transactions");

            migrationBuilder.DropTable(
                name: "cost_centers",
                schema: "ledger");

            migrationBuilder.DropIndex(
                name: "ix_transactions_cost_center_id",
                schema: "ledger",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "cost_center_id",
                schema: "ledger",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "tags",
                schema: "ledger",
                table: "transactions");
    }
}
