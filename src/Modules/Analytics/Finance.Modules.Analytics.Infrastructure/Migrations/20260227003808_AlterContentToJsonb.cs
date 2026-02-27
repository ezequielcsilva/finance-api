using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Analytics.Infrastructure.Migrations;

/// <inheritdoc />
public partial class AlterContentToJsonb : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "inbox_message_consumers", schema: "analytics");
        migrationBuilder.DropTable(name: "inbox_messages", schema: "analytics");

        migrationBuilder.CreateTable(
            name: "inbox_messages",
            schema: "analytics",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                type = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                content = table.Column<string>(type: "jsonb", nullable: false),
                occurred_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                processed_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                error = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table => table.PrimaryKey("pk_inbox_messages", x => x.id));

        migrationBuilder.CreateTable(
            name: "inbox_message_consumers",
            schema: "analytics",
            columns: table => new
            {
                inbox_message_id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false)
            },
            constraints: table => table.PrimaryKey("pk_inbox_message_consumers", x => new { x.inbox_message_id, x.name }));
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "inbox_message_consumers", schema: "analytics");
        migrationBuilder.DropTable(name: "inbox_messages", schema: "analytics");

        migrationBuilder.CreateTable(
            name: "inbox_messages",
            schema: "analytics",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                type = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                content = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                occurred_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                processed_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                error = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table => table.PrimaryKey("pk_inbox_messages", x => x.id));

        migrationBuilder.CreateTable(
            name: "inbox_message_consumers",
            schema: "analytics",
            columns: table => new
            {
                inbox_message_id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false)
            },
            constraints: table => table.PrimaryKey("pk_inbox_message_consumers", x => new { x.inbox_message_id, x.name }));
    }
}
