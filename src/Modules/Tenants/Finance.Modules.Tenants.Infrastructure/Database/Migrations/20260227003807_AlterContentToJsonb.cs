using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Tenants.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class AlterContentToJsonb : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            TRUNCATE TABLE tenancy.outbox_message_consumers;
            TRUNCATE TABLE tenancy.outbox_messages;
            """);

        migrationBuilder.AlterColumn<string>(
                name: "content",
                schema: "tenancy",
                table: "outbox_messages",
                type: "jsonb",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(2000)",
                oldMaxLength: 2000);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
            migrationBuilder.AlterColumn<string>(
                name: "content",
                schema: "tenancy",
                table: "outbox_messages",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "jsonb");
    }
}
