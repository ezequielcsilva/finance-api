using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Taxonomy.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UnifyCreditCardToExpenseCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Categorias de saída unificadas: Expense serve conta e cartão. Remove cópias CreditCard (type=2).
            migrationBuilder.Sql("DELETE FROM taxonomy.categories WHERE type = 2");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Irreversível: categorias CreditCard removidas não podem ser restauradas.
        }
    }
}
