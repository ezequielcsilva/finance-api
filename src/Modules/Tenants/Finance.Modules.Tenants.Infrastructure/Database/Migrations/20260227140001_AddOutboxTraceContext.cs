using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Tenants.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class AddOutboxTraceContext : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "trace_parent",
            schema: "tenancy",
            table: "outbox_messages",
            type: "character varying(256)",
            maxLength: 256,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "trace_state",
            schema: "tenancy",
            table: "outbox_messages",
            type: "text",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "trace_parent",
            schema: "tenancy",
            table: "outbox_messages");

        migrationBuilder.DropColumn(
            name: "trace_state",
            schema: "tenancy",
            table: "outbox_messages");
    }
}
