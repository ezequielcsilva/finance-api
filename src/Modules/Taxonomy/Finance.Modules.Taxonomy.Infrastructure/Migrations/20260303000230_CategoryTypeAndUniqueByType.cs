using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Taxonomy.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CategoryTypeAndUniqueByType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_categories_tenant_id_group_name",
                schema: "taxonomy",
                table: "categories");

            migrationBuilder.CreateIndex(
                name: "ix_categories_tenant_id_type_group_name",
                schema: "taxonomy",
                table: "categories",
                columns: new[] { "tenant_id", "type", "group", "name" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_categories_tenant_id_type_group_name",
                schema: "taxonomy",
                table: "categories");

            migrationBuilder.CreateIndex(
                name: "ix_categories_tenant_id_group_name",
                schema: "taxonomy",
                table: "categories",
                columns: new[] { "tenant_id", "group", "name" },
                unique: true);
        }
    }
}
