using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.CreditCards.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class RemovePaymentAccountIdFromCards : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "payment_account_id",
                schema: "credit_cards",
                table: "cards");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "payment_account_id",
                schema: "credit_cards",
                table: "cards",
                type: "uuid",
                nullable: true);
        }
    }
}
