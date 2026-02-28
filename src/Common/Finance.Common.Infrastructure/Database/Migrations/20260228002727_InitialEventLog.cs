using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Common.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class InitialEventLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "common");

            migrationBuilder.CreateTable(
                name: "event_log",
                schema: "common",
                columns: table => new
                {
                    event_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    occurred_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    event_type = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    aggregate_type = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                    aggregate_id = table.Column<Guid>(type: "uuid", nullable: true),
                    actor_user_id = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    severity = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    correlation_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    data = table.Column<string>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_event_log", x => x.event_id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_event_log_tenant_id_aggregate_type_aggregate_id",
                schema: "common",
                table: "event_log",
                columns: new[] { "tenant_id", "aggregate_type", "aggregate_id" });

            migrationBuilder.CreateIndex(
                name: "ix_event_log_tenant_id_event_type_occurred_at_utc",
                schema: "common",
                table: "event_log",
                columns: new[] { "tenant_id", "event_type", "occurred_at_utc" });

            migrationBuilder.CreateIndex(
                name: "ix_event_log_tenant_id_occurred_at_utc",
                schema: "common",
                table: "event_log",
                columns: new[] { "tenant_id", "occurred_at_utc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "event_log",
                schema: "common");
        }
    }
}
