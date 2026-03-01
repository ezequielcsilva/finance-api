using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Tenancy.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddTenancyFks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddForeignKey(
                name: "fk_memberships_tenants_tenant_id",
                schema: "tenancy",
                table: "memberships",
                column: "tenant_id",
                principalSchema: "tenancy",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_subscriptions_tenants_tenant_id",
                schema: "tenancy",
                table: "subscriptions",
                column: "tenant_id",
                principalSchema: "tenancy",
                principalTable: "tenants",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_memberships_tenants_tenant_id",
                schema: "tenancy",
                table: "memberships");

            migrationBuilder.DropForeignKey(
                name: "fk_subscriptions_tenants_tenant_id",
                schema: "tenancy",
                table: "subscriptions");
        }
    }
}
