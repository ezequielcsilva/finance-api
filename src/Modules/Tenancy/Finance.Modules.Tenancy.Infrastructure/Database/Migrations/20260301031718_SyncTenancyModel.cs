using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Tenancy.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class SyncTenancyModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_subscriptions_tenant_id",
                schema: "tenancy",
                table: "subscriptions");

            migrationBuilder.CreateIndex(
                name: "ix_subscriptions_tenant_id",
                schema: "tenancy",
                table: "subscriptions",
                column: "tenant_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_subscriptions_tenant_id",
                schema: "tenancy",
                table: "subscriptions");

            migrationBuilder.CreateIndex(
                name: "ix_subscriptions_tenant_id",
                schema: "tenancy",
                table: "subscriptions",
                column: "tenant_id");
        }
    }
}
