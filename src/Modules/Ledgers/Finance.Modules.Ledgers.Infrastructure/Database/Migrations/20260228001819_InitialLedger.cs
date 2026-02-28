using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Finance.Modules.Ledgers.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class InitialLedger : Migration
{
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "ledger");

            migrationBuilder.CreateTable(
                name: "ai_advice_logs",
                schema: "ledger",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    snapshot_hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    trigger = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    prompt_tokens = table.Column<int>(type: "integer", nullable: true),
                    completion_tokens = table.Column<int>(type: "integer", nullable: true),
                    response_summary = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ai_advice_logs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "alerts",
                schema: "ledger",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    snapshot_hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    severity = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    message_template_key = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    data = table.Column<string>(type: "jsonb", nullable: false),
                    suggested_actions = table.Column<string>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_alerts", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "banks",
                schema: "ledger",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_banks", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "bill_payments",
                schema: "ledger",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    bill_id = table.Column<Guid>(type: "uuid", nullable: false),
                    account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    category_id = table.Column<Guid>(type: "uuid", nullable: true),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    planned_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bill_payments", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "bills",
                schema: "ledger",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ledger_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    due_day = table.Column<int>(type: "integer", nullable: false),
                    frequency = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    category = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    is_essential = table.Column<bool>(type: "boolean", nullable: false),
                    payment_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bills", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "categories",
                schema: "ledger",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    group = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    type = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    is_system = table.Column<bool>(type: "boolean", nullable: false),
                    is_archived = table.Column<bool>(type: "boolean", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_categories", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "cost_centers",
                schema: "ledger",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cost_centers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "goals",
                schema: "ledger",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ledger_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    target_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    monthly_contribution = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    target_date = table.Column<DateOnly>(type: "date", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    reserve_account_id = table.Column<Guid>(type: "uuid", nullable: true),
                    day_of_month = table.Column<int>(type: "integer", nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_goals", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "inbox_message_consumers",
                schema: "ledger",
                columns: table => new
                {
                    inbox_message_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_inbox_message_consumers", x => new { x.inbox_message_id, x.name });
                });

            migrationBuilder.CreateTable(
                name: "inbox_messages",
                schema: "ledger",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    type = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    content = table.Column<string>(type: "jsonb", nullable: false),
                    occurred_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    processed_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    error = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_inbox_messages", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ledger_periods",
                schema: "ledger",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ledger_id = table.Column<Guid>(type: "uuid", nullable: false),
                    year = table.Column<int>(type: "integer", nullable: false),
                    month = table.Column<int>(type: "integer", nullable: false),
                    is_closed = table.Column<bool>(type: "boolean", nullable: false),
                    closed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    closed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ledger_periods", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ledgers",
                schema: "ledger",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    type = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ledgers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "outbox_message_consumers",
                schema: "ledger",
                columns: table => new
                {
                    outbox_message_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_outbox_message_consumers", x => new { x.outbox_message_id, x.name });
                });

            migrationBuilder.CreateTable(
                name: "outbox_messages",
                schema: "ledger",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    type = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    content = table.Column<string>(type: "jsonb", nullable: false),
                    occurred_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    processed_on_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    error = table.Column<string>(type: "text", nullable: true),
                    trace_parent = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    trace_state = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_outbox_messages", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "planned_transactions",
                schema: "ledger",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ledger_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    planned_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    source_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    source_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    linked_transaction_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_planned_transactions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "reconciliation_discrepancies",
                schema: "ledger",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    discrepancy_type = table.Column<int>(type: "integer", nullable: false),
                    transaction_ids_json = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    amount = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    occurred_date = table.Column<DateOnly>(type: "date", nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    detected_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_reconciliation_discrepancies", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tenant_ai_advice_settings",
                schema: "ledger",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    min_hours_between_calls = table.Column<int>(type: "integer", nullable: false),
                    monthly_commitment_increase_pct_threshold = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    bills_cluster_15_to_20_ratio_threshold = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    card_utilization_pct_threshold = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    large_transaction_amount_threshold = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tenant_ai_advice_settings", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "transfer_plans",
                schema: "ledger",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    from_ledger_id = table.Column<Guid>(type: "uuid", nullable: false),
                    to_ledger_id = table.Column<Guid>(type: "uuid", nullable: false),
                    rule_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    day_of_month = table.Column<int>(type: "integer", nullable: false),
                    amount_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    fixed_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    transfer_kind = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    is_enabled = table.Column<bool>(type: "boolean", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_transfer_plans", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "accounts",
                schema: "ledger",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ledger_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    account_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    bank_id = table.Column<Guid>(type: "uuid", nullable: true),
                    agency = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    account_type = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    closing_day = table.Column<int>(type: "integer", nullable: true),
                    due_day = table.Column<int>(type: "integer", nullable: true),
                    payment_account_id = table.Column<Guid>(type: "uuid", nullable: true),
                    credit_limit = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_accounts", x => x.id);
                    table.ForeignKey(
                        name: "fk_accounts_banks_bank_id",
                        column: x => x.bank_id,
                        principalSchema: "ledger",
                        principalTable: "banks",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "category_budgets",
                schema: "ledger",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    category_id = table.Column<Guid>(type: "uuid", nullable: false),
                    year = table.Column<int>(type: "integer", nullable: false),
                    month = table.Column<int>(type: "integer", nullable: false),
                    amount_planned = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_category_budgets", x => x.id);
                    table.ForeignKey(
                        name: "fk_category_budgets_categories_category_id",
                        column: x => x.category_id,
                        principalSchema: "ledger",
                        principalTable: "categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "transactions",
                schema: "ledger",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    occurred_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    reversal_of_transaction_id = table.Column<Guid>(type: "uuid", nullable: true),
                    transfer_group_id = table.Column<Guid>(type: "uuid", nullable: true),
                    transfer_kind = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    category_id = table.Column<Guid>(type: "uuid", nullable: true),
                    cost_center_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tags = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_transactions", x => x.id);
                    table.ForeignKey(
                        name: "fk_transactions_categories_category_id",
                        column: x => x.category_id,
                        principalSchema: "ledger",
                        principalTable: "categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_transactions_cost_centers_cost_center_id",
                        column: x => x.cost_center_id,
                        principalSchema: "ledger",
                        principalTable: "cost_centers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "installment_plans",
                schema: "ledger",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ledger_id = table.Column<Guid>(type: "uuid", nullable: false),
                    account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    kind = table.Column<int>(type: "integer", nullable: false),
                    description = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    category_id = table.Column<Guid>(type: "uuid", nullable: true),
                    total_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    installment_count = table.Column<int>(type: "integer", nullable: false),
                    purchase_date = table.Column<DateTime>(type: "date", nullable: false),
                    first_installment_date = table.Column<DateTime>(type: "date", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_installment_plans", x => x.id);
                    table.ForeignKey(
                        name: "fk_installment_plans_accounts_account_id",
                        column: x => x.account_id,
                        principalSchema: "ledger",
                        principalTable: "accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_installment_plans_categories_category_id",
                        column: x => x.category_id,
                        principalSchema: "ledger",
                        principalTable: "categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_installment_plans_ledgers_ledger_id",
                        column: x => x.ledger_id,
                        principalSchema: "ledger",
                        principalTable: "ledgers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "installment_settlements",
                schema: "ledger",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    installment_plan_id = table.Column<Guid>(type: "uuid", nullable: false),
                    settled_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    discount_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    settled_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    settlement_kind = table.Column<int>(type: "integer", nullable: false),
                    installment_number = table.Column<int>(type: "integer", nullable: true),
                    transaction_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_installment_settlements", x => x.id);
                    table.ForeignKey(
                        name: "fk_installment_settlements_installment_plans_installment_plan_",
                        column: x => x.installment_plan_id,
                        principalSchema: "ledger",
                        principalTable: "installment_plans",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                schema: "ledger",
                table: "banks",
                columns: new[] { "id", "code", "created_at_utc", "is_active", "name" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), "001", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Banco do Brasil" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "104", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Caixa Economica Federal" },
                    { new Guid("33333333-3333-3333-3333-333333333333"), "237", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Bradesco" },
                    { new Guid("44444444-4444-4444-4444-444444444444"), "341", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Itau Unibanco" },
                    { new Guid("55555555-5555-5555-5555-555555555555"), "033", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Santander" },
                    { new Guid("66666666-6666-6666-6666-666666666666"), "260", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Nu Pagamentos (Nubank)" },
                    { new Guid("77777777-7777-7777-7777-777777777777"), "077", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Banco Inter" },
                    { new Guid("90000000-0000-0000-0000-000000000003"), "003", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Banco da Amazonia" },
                    { new Guid("90000000-0000-0000-0000-000000000004"), "004", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Banco do Nordeste do Brasil" },
                    { new Guid("90000000-0000-0000-0000-000000000021"), "021", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Banestes" },
                    { new Guid("90000000-0000-0000-0000-000000000041"), "041", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Banrisul" },
                    { new Guid("90000000-0000-0000-0000-000000000070"), "070", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "BRB - Banco de Brasilia" },
                    { new Guid("90000000-0000-0000-0000-000000000085"), "085", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Ailos - Cooperativa Central" },
                    { new Guid("90000000-0000-0000-0000-000000000121"), "121", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Agibank" },
                    { new Guid("90000000-0000-0000-0000-000000000133"), "133", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Cresol" },
                    { new Guid("90000000-0000-0000-0000-000000000136"), "136", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Unicred do Brasil" },
                    { new Guid("90000000-0000-0000-0000-000000000197"), "197", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Stone Pagamentos" },
                    { new Guid("90000000-0000-0000-0000-000000000208"), "208", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "BTG Pactual" },
                    { new Guid("90000000-0000-0000-0000-000000000212"), "212", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Banco Original" },
                    { new Guid("90000000-0000-0000-0000-000000000218"), "218", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Banco BS2" },
                    { new Guid("90000000-0000-0000-0000-000000000246"), "246", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Banco ABC Brasil" },
                    { new Guid("90000000-0000-0000-0000-000000000290"), "290", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "PagBank" },
                    { new Guid("90000000-0000-0000-0000-000000000318"), "318", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Banco BMG" },
                    { new Guid("90000000-0000-0000-0000-000000000323"), "323", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Mercado Pago" },
                    { new Guid("90000000-0000-0000-0000-000000000336"), "336", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Banco C6" },
                    { new Guid("90000000-0000-0000-0000-000000000389"), "389", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Banco Mercantil do Brasil" },
                    { new Guid("90000000-0000-0000-0000-000000000422"), "422", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Banco Safra" },
                    { new Guid("90000000-0000-0000-0000-000000000623"), "623", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Banco PAN" },
                    { new Guid("90000000-0000-0000-0000-000000000633"), "633", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Banco Rendimento" },
                    { new Guid("90000000-0000-0000-0000-000000000655"), "655", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Banco Votorantim" },
                    { new Guid("90000000-0000-0000-0000-000000000707"), "707", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Banco Daycoval" },
                    { new Guid("90000000-0000-0000-0000-000000000748"), "748", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Sicredi" },
                    { new Guid("90000000-0000-0000-0000-000000000756"), "756", new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Utc), true, "Sicoob" }
                });

            migrationBuilder.CreateIndex(
                name: "ix_accounts_bank_id",
                schema: "ledger",
                table: "accounts",
                column: "bank_id");

            migrationBuilder.CreateIndex(
                name: "ix_ai_advice_logs_tenant_id_created_at_utc",
                schema: "ledger",
                table: "ai_advice_logs",
                columns: new[] { "tenant_id", "created_at_utc" });

            migrationBuilder.CreateIndex(
                name: "ix_alerts_tenant_id_is_active_created_at_utc",
                schema: "ledger",
                table: "alerts",
                columns: new[] { "tenant_id", "is_active", "created_at_utc" });

            migrationBuilder.CreateIndex(
                name: "ix_banks_code",
                schema: "ledger",
                table: "banks",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_bill_payments_tenant_id_bill_id_planned_date",
                schema: "ledger",
                table: "bill_payments",
                columns: new[] { "tenant_id", "bill_id", "planned_date" });

            migrationBuilder.CreateIndex(
                name: "ix_bills_tenant_id_ledger_id",
                schema: "ledger",
                table: "bills",
                columns: new[] { "tenant_id", "ledger_id" });

            migrationBuilder.CreateIndex(
                name: "ix_categories_tenant_id_group_name",
                schema: "ledger",
                table: "categories",
                columns: new[] { "tenant_id", "group", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_categories_tenant_id_is_archived",
                schema: "ledger",
                table: "categories",
                columns: new[] { "tenant_id", "is_archived" });

            migrationBuilder.CreateIndex(
                name: "ix_category_budgets_category_id",
                schema: "ledger",
                table: "category_budgets",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "ix_category_budgets_tenant_id_category_id_year_month",
                schema: "ledger",
                table: "category_budgets",
                columns: new[] { "tenant_id", "category_id", "year", "month" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_cost_centers_tenant_id_code",
                schema: "ledger",
                table: "cost_centers",
                columns: new[] { "tenant_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_goals_tenant_id_ledger_id",
                schema: "ledger",
                table: "goals",
                columns: new[] { "tenant_id", "ledger_id" });

            migrationBuilder.CreateIndex(
                name: "ix_installment_plans_account_id",
                schema: "ledger",
                table: "installment_plans",
                column: "account_id");

            migrationBuilder.CreateIndex(
                name: "ix_installment_plans_category_id",
                schema: "ledger",
                table: "installment_plans",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "ix_installment_plans_ledger_id",
                schema: "ledger",
                table: "installment_plans",
                column: "ledger_id");

            migrationBuilder.CreateIndex(
                name: "ix_installment_plans_tenant_id_account_id",
                schema: "ledger",
                table: "installment_plans",
                columns: new[] { "tenant_id", "account_id" });

            migrationBuilder.CreateIndex(
                name: "ix_installment_plans_tenant_id_ledger_id_first_installment_date",
                schema: "ledger",
                table: "installment_plans",
                columns: new[] { "tenant_id", "ledger_id", "first_installment_date" });

            migrationBuilder.CreateIndex(
                name: "ix_installment_settlements_installment_plan_id",
                schema: "ledger",
                table: "installment_settlements",
                column: "installment_plan_id");

            migrationBuilder.CreateIndex(
                name: "ix_installment_settlements_installment_plan_id_installment_num",
                schema: "ledger",
                table: "installment_settlements",
                columns: new[] { "installment_plan_id", "installment_number" });

            migrationBuilder.CreateIndex(
                name: "ix_ledger_periods_tenant_id_ledger_id_year_month",
                schema: "ledger",
                table: "ledger_periods",
                columns: new[] { "tenant_id", "ledger_id", "year", "month" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_planned_transactions_tenant_id_ledger_id_planned_date",
                schema: "ledger",
                table: "planned_transactions",
                columns: new[] { "tenant_id", "ledger_id", "planned_date" });

            migrationBuilder.CreateIndex(
                name: "ix_planned_transactions_tenant_id_source_type_source_id_planne",
                schema: "ledger",
                table: "planned_transactions",
                columns: new[] { "tenant_id", "source_type", "source_id", "planned_date" });

            migrationBuilder.CreateIndex(
                name: "ix_reconciliation_discrepancies_tenant_id_account_id_detected_",
                schema: "ledger",
                table: "reconciliation_discrepancies",
                columns: new[] { "tenant_id", "account_id", "detected_at_utc" });

            migrationBuilder.CreateIndex(
                name: "ix_tenant_ai_advice_settings_tenant_id",
                schema: "ledger",
                table: "tenant_ai_advice_settings",
                column: "tenant_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_transactions_category_id",
                schema: "ledger",
                table: "transactions",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "ix_transactions_cost_center_id",
                schema: "ledger",
                table: "transactions",
                column: "cost_center_id");

            migrationBuilder.CreateIndex(
                name: "ix_transfer_plans_tenant_id_from_ledger_id_to_ledger_id",
                schema: "ledger",
                table: "transfer_plans",
                columns: new[] { "tenant_id", "from_ledger_id", "to_ledger_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ai_advice_logs",
                schema: "ledger");

            migrationBuilder.DropTable(
                name: "alerts",
                schema: "ledger");

            migrationBuilder.DropTable(
                name: "bill_payments",
                schema: "ledger");

            migrationBuilder.DropTable(
                name: "bills",
                schema: "ledger");

            migrationBuilder.DropTable(
                name: "category_budgets",
                schema: "ledger");

            migrationBuilder.DropTable(
                name: "goals",
                schema: "ledger");

            migrationBuilder.DropTable(
                name: "inbox_message_consumers",
                schema: "ledger");

            migrationBuilder.DropTable(
                name: "inbox_messages",
                schema: "ledger");

            migrationBuilder.DropTable(
                name: "installment_settlements",
                schema: "ledger");

            migrationBuilder.DropTable(
                name: "ledger_periods",
                schema: "ledger");

            migrationBuilder.DropTable(
                name: "outbox_message_consumers",
                schema: "ledger");

            migrationBuilder.DropTable(
                name: "outbox_messages",
                schema: "ledger");

            migrationBuilder.DropTable(
                name: "planned_transactions",
                schema: "ledger");

            migrationBuilder.DropTable(
                name: "reconciliation_discrepancies",
                schema: "ledger");

            migrationBuilder.DropTable(
                name: "tenant_ai_advice_settings",
                schema: "ledger");

            migrationBuilder.DropTable(
                name: "transactions",
                schema: "ledger");

            migrationBuilder.DropTable(
                name: "transfer_plans",
                schema: "ledger");

            migrationBuilder.DropTable(
                name: "installment_plans",
                schema: "ledger");

            migrationBuilder.DropTable(
                name: "cost_centers",
                schema: "ledger");

            migrationBuilder.DropTable(
                name: "accounts",
                schema: "ledger");

            migrationBuilder.DropTable(
                name: "categories",
                schema: "ledger");

            migrationBuilder.DropTable(
                name: "ledgers",
                schema: "ledger");

            migrationBuilder.DropTable(
                name: "banks",
                schema: "ledger");
        }
}
