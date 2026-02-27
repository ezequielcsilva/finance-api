using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Ledgers.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class AlterContentToJsonb : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            TRUNCATE TABLE ledger.outbox_message_consumers;
            TRUNCATE TABLE ledger.inbox_message_consumers;
            TRUNCATE TABLE ledger.outbox_messages;
            TRUNCATE TABLE ledger.inbox_messages;
            """);

        migrationBuilder.AlterColumn<string>(
            name: "content",
            schema: "ledger",
            table: "outbox_messages",
            type: "jsonb",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(2000)",
            oldMaxLength: 2000);

        migrationBuilder.AlterColumn<string>(
            name: "content",
            schema: "ledger",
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
            schema: "ledger",
            table: "outbox_messages",
            type: "character varying(2000)",
            maxLength: 2000,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "jsonb");

        migrationBuilder.AlterColumn<string>(
            name: "content",
            schema: "ledger",
            table: "inbox_messages",
            type: "character varying(2000)",
            maxLength: 2000,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "jsonb");
    }
}
