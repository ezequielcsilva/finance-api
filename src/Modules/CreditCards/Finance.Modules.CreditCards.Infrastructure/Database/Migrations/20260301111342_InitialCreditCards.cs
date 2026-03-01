using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.CreditCards.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreditCards : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "credit_cards");

            migrationBuilder.CreateTable(
                name: "cards",
                schema: "credit_cards",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ledger_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    closing_day = table.Column<int>(type: "integer", nullable: false),
                    due_day = table.Column<int>(type: "integer", nullable: false),
                    payment_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    credit_limit = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    color = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: true),
                    last4 = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    network = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    currency_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false, defaultValue: "BRL"),
                    bank_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cards", x => x.id);
                    table.CheckConstraint("chk_closing_day", "closing_day BETWEEN 1 AND 31");
                    table.CheckConstraint("chk_due_day", "due_day BETWEEN 1 AND 31");
                });

            migrationBuilder.CreateTable(
                name: "statements",
                schema: "credit_cards",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    card_id = table.Column<Guid>(type: "uuid", nullable: false),
                    year = table.Column<int>(type: "integer", nullable: false),
                    month = table.Column<int>(type: "integer", nullable: false),
                    due_date = table.Column<DateOnly>(type: "date", nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    total_charges = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    total_payments = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    period_start_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    period_end_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    closing_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    closed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_statements", x => x.id);
                    table.ForeignKey(
                        name: "fk_statements_cards_card_id",
                        column: x => x.card_id,
                        principalSchema: "credit_cards",
                        principalTable: "cards",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "charges",
                schema: "credit_cards",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    statement_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    occurred_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    category_id = table.Column<Guid>(type: "uuid", nullable: true),
                    notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    installment_group_id = table.Column<Guid>(type: "uuid", nullable: true),
                    installment_index = table.Column<int>(type: "integer", nullable: true),
                    installment_count = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_charges", x => x.id);
                    table.CheckConstraint("chk_charge_amount_non_positive", "amount <= 0");
                    table.ForeignKey(
                        name: "fk_charges_statements_statement_id",
                        column: x => x.statement_id,
                        principalSchema: "credit_cards",
                        principalTable: "statements",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "payments",
                schema: "credit_cards",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    statement_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    occurred_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    transfer_group_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_payments", x => x.id);
                    table.CheckConstraint("chk_payment_amount_positive", "amount > 0");
                    table.ForeignKey(
                        name: "fk_payments_statements_statement_id",
                        column: x => x.statement_id,
                        principalSchema: "credit_cards",
                        principalTable: "statements",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "charge_tags",
                schema: "credit_cards",
                columns: table => new
                {
                    charge_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tag_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_charge_tags", x => new { x.charge_id, x.tag_id });
                    table.ForeignKey(
                        name: "fk_charge_tags_charges_charge_id",
                        column: x => x.charge_id,
                        principalSchema: "credit_cards",
                        principalTable: "charges",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_charges_statement_id",
                schema: "credit_cards",
                table: "charges",
                column: "statement_id");

            migrationBuilder.CreateIndex(
                name: "ix_payments_statement_id",
                schema: "credit_cards",
                table: "payments",
                column: "statement_id");

            migrationBuilder.CreateIndex(
                name: "ix_statements_card_id_period_start_at_utc_period_end_at_utc",
                schema: "credit_cards",
                table: "statements",
                columns: new[] { "card_id", "period_start_at_utc", "period_end_at_utc" });

            migrationBuilder.CreateIndex(
                name: "ix_statements_card_id_year_month",
                schema: "credit_cards",
                table: "statements",
                columns: new[] { "card_id", "year", "month" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "charge_tags",
                schema: "credit_cards");

            migrationBuilder.DropTable(
                name: "payments",
                schema: "credit_cards");

            migrationBuilder.DropTable(
                name: "charges",
                schema: "credit_cards");

            migrationBuilder.DropTable(
                name: "statements",
                schema: "credit_cards");

            migrationBuilder.DropTable(
                name: "cards",
                schema: "credit_cards");
        }
    }
}
