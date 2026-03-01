using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Tenancy.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddBusinessEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "business_entities",
                schema: "tenancy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    document = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_business_entities", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_business_entities_tenant_id",
                schema: "tenancy",
                table: "business_entities",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ux_business_entities_tenant_document",
                schema: "tenancy",
                table: "business_entities",
                columns: new[] { "tenant_id", "document" },
                unique: true,
                filter: "document IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "business_entities",
                schema: "tenancy");
        }
    }
}
