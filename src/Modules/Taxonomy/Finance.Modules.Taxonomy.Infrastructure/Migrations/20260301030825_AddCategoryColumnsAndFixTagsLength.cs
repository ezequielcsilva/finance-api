using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Taxonomy.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCategoryColumnsAndFixTagsLength : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "name",
                schema: "taxonomy",
                table: "tags",
                type: "character varying(80)",
                maxLength: 80,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AddColumn<string>(
                name: "color",
                schema: "taxonomy",
                table: "categories",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "group_order",
                schema: "taxonomy",
                table: "categories",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "icon",
                schema: "taxonomy",
                table: "categories",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "parent_id",
                schema: "taxonomy",
                table: "categories",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "sort_order",
                schema: "taxonomy",
                table: "categories",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "ix_categories_parent_id",
                schema: "taxonomy",
                table: "categories",
                column: "parent_id");

            migrationBuilder.AddForeignKey(
                name: "fk_categories_categories_parent_id",
                schema: "taxonomy",
                table: "categories",
                column: "parent_id",
                principalSchema: "taxonomy",
                principalTable: "categories",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_categories_categories_parent_id",
                schema: "taxonomy",
                table: "categories");

            migrationBuilder.DropIndex(
                name: "ix_categories_parent_id",
                schema: "taxonomy",
                table: "categories");

            migrationBuilder.DropColumn(
                name: "color",
                schema: "taxonomy",
                table: "categories");

            migrationBuilder.DropColumn(
                name: "group_order",
                schema: "taxonomy",
                table: "categories");

            migrationBuilder.DropColumn(
                name: "icon",
                schema: "taxonomy",
                table: "categories");

            migrationBuilder.DropColumn(
                name: "parent_id",
                schema: "taxonomy",
                table: "categories");

            migrationBuilder.DropColumn(
                name: "sort_order",
                schema: "taxonomy",
                table: "categories");

            migrationBuilder.AlterColumn<string>(
                name: "name",
                schema: "taxonomy",
                table: "tags",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(80)",
                oldMaxLength: 80);
        }
    }
}
