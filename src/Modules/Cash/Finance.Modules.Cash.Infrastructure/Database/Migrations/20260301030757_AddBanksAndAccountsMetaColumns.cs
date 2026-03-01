using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Cash.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddBanksAndAccountsMetaColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "brand_color",
                schema: "cash",
                table: "banks",
                type: "character varying(7)",
                maxLength: 7,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "country_code",
                schema: "cash",
                table: "banks",
                type: "character varying(2)",
                maxLength: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "display_name",
                schema: "cash",
                table: "banks",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "logo_key",
                schema: "cash",
                table: "banks",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "logo_url",
                schema: "cash",
                table: "banks",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "color",
                schema: "cash",
                table: "accounts",
                type: "character varying(7)",
                maxLength: 7,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "currency_code",
                schema: "cash",
                table: "accounts",
                type: "character varying(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "BRL");

            migrationBuilder.AddColumn<string>(
                name: "icon",
                schema: "cash",
                table: "accounts",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "brand_color",
                schema: "cash",
                table: "banks");

            migrationBuilder.DropColumn(
                name: "country_code",
                schema: "cash",
                table: "banks");

            migrationBuilder.DropColumn(
                name: "display_name",
                schema: "cash",
                table: "banks");

            migrationBuilder.DropColumn(
                name: "logo_key",
                schema: "cash",
                table: "banks");

            migrationBuilder.DropColumn(
                name: "logo_url",
                schema: "cash",
                table: "banks");

            migrationBuilder.DropColumn(
                name: "color",
                schema: "cash",
                table: "accounts");

            migrationBuilder.DropColumn(
                name: "currency_code",
                schema: "cash",
                table: "accounts");

            migrationBuilder.DropColumn(
                name: "icon",
                schema: "cash",
                table: "accounts");
        }
    }
}
