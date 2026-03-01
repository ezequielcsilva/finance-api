using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.CreditCards.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class MakePaymentAccountIdNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "payment_account_id",
                schema: "credit_cards",
                table: "cards",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "payment_account_id",
                schema: "credit_cards",
                table: "cards",
                type: "uuid",
                nullable: false,
                defaultValue: Guid.Empty,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);
        }
    }
}
