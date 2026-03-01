using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Cash.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class UpdateIdempotencyKeysSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "request_hash",
                schema: "cash",
                table: "idempotency_keys",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.Sql("""
                ALTER TABLE cash.idempotency_keys
                ALTER COLUMN response_json TYPE jsonb
                USING response_json::jsonb
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ALTER TABLE cash.idempotency_keys
                ALTER COLUMN response_json TYPE text
                USING response_json::text
                """);

            migrationBuilder.DropColumn(
                name: "request_hash",
                schema: "cash",
                table: "idempotency_keys");
        }
    }
}
