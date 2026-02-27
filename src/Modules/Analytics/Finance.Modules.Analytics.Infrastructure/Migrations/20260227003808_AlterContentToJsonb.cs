using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Analytics.Infrastructure.Migrations;

/// <inheritdoc />
public partial class AlterContentToJsonb : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            TRUNCATE TABLE analytics.inbox_message_consumers;
            TRUNCATE TABLE analytics.inbox_messages;
            """);

        migrationBuilder.AlterColumn<string>(
                name: "content",
                schema: "analytics",
                table: "inbox_messages",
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
                schema: "analytics",
                table: "inbox_messages",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "jsonb");
    }
}
