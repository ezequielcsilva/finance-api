using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Cash.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddPocketAccountAndIdempotency : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "chk_account_type",
                table: "accounts",
                schema: "cash");

            migrationBuilder.AddColumn<Guid>(
                name: "parent_account_id",
                schema: "cash",
                table: "accounts",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "chk_account_type",
                schema: "cash",
                table: "accounts",
                sql: "account_type IN (0, 1, 2, 3)");

            migrationBuilder.CreateTable(
                name: "idempotency_keys",
                schema: "cash",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    key = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    scope = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    response_json = table.Column<string>(type: "text", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_idempotency_keys", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_idempotency_keys_tenant_id_key_scope",
                schema: "cash",
                table: "idempotency_keys",
                columns: new[] { "tenant_id", "key", "scope" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "idempotency_keys",
                schema: "cash");

            migrationBuilder.DropCheckConstraint(
                name: "chk_account_type",
                table: "accounts",
                schema: "cash");

            migrationBuilder.DropColumn(
                name: "parent_account_id",
                schema: "cash",
                table: "accounts");

            migrationBuilder.AddCheckConstraint(
                name: "chk_account_type",
                schema: "cash",
                table: "accounts",
                sql: "account_type IN (0, 1, 2)");
        }
    }
}
