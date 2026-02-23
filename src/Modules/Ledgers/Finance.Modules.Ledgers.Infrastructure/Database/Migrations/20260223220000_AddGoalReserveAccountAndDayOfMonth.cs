using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Ledgers.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class AddGoalReserveAccountAndDayOfMonth : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "reserve_account_id",
            schema: "ledger",
            table: "goals",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "day_of_month",
            schema: "ledger",
            table: "goals",
            type: "integer",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "reserve_account_id",
            schema: "ledger",
            table: "goals");

        migrationBuilder.DropColumn(
            name: "day_of_month",
            schema: "ledger",
            table: "goals");
    }
}
