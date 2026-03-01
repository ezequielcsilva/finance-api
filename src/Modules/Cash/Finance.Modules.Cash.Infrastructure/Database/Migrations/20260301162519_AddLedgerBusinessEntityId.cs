using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Cash.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddLedgerBusinessEntityId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "business_entity_id",
                schema: "cash",
                table: "ledgers",
                type: "uuid",
                nullable: true);

            // Migrate enum: old PJ=0, PF=1 → new Personal=0, Business=1.
            // Remove old PJ (no BusinessEntity). PF (1) → Personal (0).
            migrationBuilder.Sql("DELETE FROM cash.ledgers WHERE type = 0");
            migrationBuilder.Sql("UPDATE cash.ledgers SET type = 0 WHERE type = 1");

            migrationBuilder.AddCheckConstraint(
                name: "chk_ledger_business_entity",
                schema: "cash",
                table: "ledgers",
                sql: "(type = 0 AND business_entity_id IS NULL) OR (type = 1 AND business_entity_id IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "ix_ledgers_business_entity_id",
                schema: "cash",
                table: "ledgers",
                column: "business_entity_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_ledgers_business_entity_id",
                schema: "cash",
                table: "ledgers");
            migrationBuilder.DropCheckConstraint(name: "chk_ledger_business_entity", schema: "cash", table: "ledgers");
            migrationBuilder.DropColumn(
                name: "business_entity_id",
                schema: "cash",
                table: "ledgers");
        }
    }
}
