using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Cash.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddTransactionTagsAndNotes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "tags",
                schema: "cash",
                table: "transactions");

            migrationBuilder.AddColumn<string>(
                name: "notes",
                schema: "cash",
                table: "transactions",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "chk_amount_not_zero",
                schema: "cash",
                table: "transactions",
                sql: "amount <> 0");

            migrationBuilder.CreateTable(
                name: "transaction_tags",
                schema: "cash",
                columns: table => new
                {
                    transaction_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tag_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_transaction_tags", x => new { x.transaction_id, x.tag_id });
                    table.ForeignKey(
                        name: "fk_transaction_tags_transactions_transaction_id",
                        column: x => x.transaction_id,
                        principalSchema: "cash",
                        principalTable: "transactions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_transaction_tags_transaction_id",
                schema: "cash",
                table: "transaction_tags",
                column: "transaction_id");

            migrationBuilder.CreateIndex(
                name: "ix_transaction_tags_tag_id",
                schema: "cash",
                table: "transaction_tags",
                column: "tag_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_transaction_tags_tag_id",
                schema: "cash",
                table: "transaction_tags");

            migrationBuilder.DropIndex(
                name: "ix_transaction_tags_transaction_id",
                schema: "cash",
                table: "transaction_tags");

            migrationBuilder.DropTable(
                name: "transaction_tags",
                schema: "cash");

            migrationBuilder.DropCheckConstraint(
                name: "chk_amount_not_zero",
                schema: "cash",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "notes",
                schema: "cash",
                table: "transactions");

            migrationBuilder.AddColumn<string>(
                name: "tags",
                schema: "cash",
                table: "transactions",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);
        }
    }
}
