using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.CreditCards.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddPaidAtUtcToCharges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "paid_at_utc",
                schema: "credit_cards",
                table: "charges",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "paid_at_utc",
                schema: "credit_cards",
                table: "charges");
        }
    }
}

