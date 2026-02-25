using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Ledgers.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class AddCategoryTypeIncomeExpense : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "type",
            schema: "ledger",
            table: "categories",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.Sql(
            """
            UPDATE ledger.categories
            SET "type" = CASE
                WHEN "group" IN ('Income', 'Receitas') THEN 1
                ELSE 0
            END
            WHERE is_system = true;
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "type",
            schema: "ledger",
            table: "categories");
    }
}
