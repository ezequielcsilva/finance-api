using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Tenancy.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddPlansAndStripeToSubscriptions : Migration
    {
        private static readonly Guid FreePlanId = Guid.Parse("11111111-1111-1111-1111-111111111101");
        private static readonly Guid PfPlusPlanId = Guid.Parse("11111111-1111-1111-1111-111111111102");
        private static readonly Guid BusinessPlanId = Guid.Parse("11111111-1111-1111-1111-111111111103");
        private static readonly Guid BusinessPlusPlanId = Guid.Parse("11111111-1111-1111-1111-111111111104");

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Create plans table
            migrationBuilder.CreateTable(
                name: "plans",
                schema: "tenancy",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    stripe_product_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    stripe_price_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_plans", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_plans_code",
                schema: "tenancy",
                table: "plans",
                column: "code",
                unique: true);

            // 2. Seed plans
            var plansSeed = new object[][]
            {
                [FreePlanId, "FREE", "Free", true, 0, null, null, new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)],
                [PfPlusPlanId, "PF_PLUS", "PF+", true, 1, null, null, new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)],
                [BusinessPlanId, "BUSINESS", "Business", true, 2, null, null, new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)],
                [BusinessPlusPlanId, "BUSINESS_PLUS", "Business+", true, 3, null, null, new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)]
            };
            foreach (object[] row in plansSeed)
            {
                migrationBuilder.InsertData(
                    schema: "tenancy",
                    table: "plans",
                    columns: ["id", "code", "name", "is_active", "sort_order", "stripe_product_id", "stripe_price_id", "created_at_utc"],
                    values: row);
            }

            // 3. Create plan_entitlements and seed
            migrationBuilder.CreateTable(
                name: "plan_entitlements",
                schema: "tenancy",
                columns: table => new
                {
                    plan_id = table.Column<Guid>(type: "uuid", nullable: false),
                    max_pf_ledgers = table.Column<int>(type: "integer", nullable: false),
                    max_business_ledgers = table.Column<int>(type: "integer", nullable: false),
                    max_accounts = table.Column<int>(type: "integer", nullable: false),
                    max_cards = table.Column<int>(type: "integer", nullable: false),
                    max_transactions_per_month = table.Column<int>(type: "integer", nullable: false),
                    max_business_transactions_per_month = table.Column<int>(type: "integer", nullable: false),
                    feature_pj_reporting_enabled = table.Column<bool>(type: "boolean", nullable: false),
                    feature_attachments_enabled = table.Column<bool>(type: "boolean", nullable: false),
                    feature_import_enabled = table.Column<bool>(type: "boolean", nullable: false),
                    feature_webhooks_enabled = table.Column<bool>(type: "boolean", nullable: false),
                    feature_advanced_projection_enabled = table.Column<bool>(type: "boolean", nullable: false),
                    feature_business_ledger_enabled = table.Column<bool>(type: "boolean", nullable: false),
                    feature_full_pj_enabled = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_plan_entitlements", x => x.plan_id);
                    table.ForeignKey(
                        name: "fk_plan_entitlements_plans_plan_id",
                        column: x => x.plan_id,
                        principalSchema: "tenancy",
                        principalTable: "plans",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            // FREE: 1 PF, 0 Business, 3 accounts, 1 card, 50 tx/month, 0 business tx
            // PF+: 1 PF, 0 Business, 10 accounts, 3 cards, 500 tx/month, 0
            // BUSINESS: 1 PF, 1 Business, 20 accounts, 5 cards, 2000 tx, 500 business
            // BUSINESS+: unlimited
            var entitlementsSeed = new object[][]
            {
                [FreePlanId, 1, 0, 3, 1, 50, 0, false, false, false, false, false, false, false],
                [PfPlusPlanId, 1, 0, 10, 3, 500, 0, false, true, false, false, true, false, false],
                [BusinessPlanId, 1, 1, 20, 5, 2000, 500, true, true, true, true, true, true, false],
                [BusinessPlusPlanId, 1, 5, 100, 20, 50000, 10000, true, true, true, true, true, true, true]
            };
            foreach (object[] row in entitlementsSeed)
            {
                migrationBuilder.InsertData(
                    schema: "tenancy",
                    table: "plan_entitlements",
                    columns: ["plan_id", "max_pf_ledgers", "max_business_ledgers", "max_accounts", "max_cards", "max_transactions_per_month", "max_business_transactions_per_month", "feature_pj_reporting_enabled", "feature_attachments_enabled", "feature_import_enabled", "feature_webhooks_enabled", "feature_advanced_projection_enabled", "feature_business_ledger_enabled", "feature_full_pj_enabled"],
                    values: row);
            }

            // 4. Add new columns to subscriptions (plan_id nullable initially for data migration)
            migrationBuilder.AddColumn<bool>(
                name: "cancel_at_period_end",
                schema: "tenancy",
                table: "subscriptions",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "current_period_end_utc",
                schema: "tenancy",
                table: "subscriptions",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "current_period_start_utc",
                schema: "tenancy",
                table: "subscriptions",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "plan_id",
                schema: "tenancy",
                table: "subscriptions",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "stripe_customer_id",
                schema: "tenancy",
                table: "subscriptions",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "stripe_subscription_id",
                schema: "tenancy",
                table: "subscriptions",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            // 5. Migrate data: plan int -> plan_id
            migrationBuilder.Sql(@"
                UPDATE tenancy.subscriptions s
                SET plan_id = p.id
                FROM tenancy.plans p
                WHERE p.code = CASE s.plan
                    WHEN 0 THEN 'FREE'
                    WHEN 1 THEN 'PF_PLUS'
                    WHEN 2 THEN 'BUSINESS'
                    ELSE 'FREE'
                END
            ");

            // 6. Set plan_id for any nulls (safety)
            migrationBuilder.Sql(@"
                UPDATE tenancy.subscriptions
                SET plan_id = '" + FreePlanId + @"'
                WHERE plan_id IS NULL
            ");

            // 7. Make plan_id NOT NULL
            migrationBuilder.AlterColumn<Guid>(
                name: "plan_id",
                schema: "tenancy",
                table: "subscriptions",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            // 8. Drop plan column
            migrationBuilder.DropColumn(
                name: "plan",
                schema: "tenancy",
                table: "subscriptions");

            // 9. Add FK and index
            migrationBuilder.CreateIndex(
                name: "ix_subscriptions_plan_id",
                schema: "tenancy",
                table: "subscriptions",
                column: "plan_id");

            migrationBuilder.AddForeignKey(
                name: "fk_subscriptions_plans_plan_id",
                schema: "tenancy",
                table: "subscriptions",
                column: "plan_id",
                principalSchema: "tenancy",
                principalTable: "plans",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_subscriptions_plans_plan_id",
                schema: "tenancy",
                table: "subscriptions");

            migrationBuilder.DropIndex(
                name: "ix_subscriptions_plan_id",
                schema: "tenancy",
                table: "subscriptions");

            migrationBuilder.AddColumn<int>(
                name: "plan",
                schema: "tenancy",
                table: "subscriptions",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql(@"
                UPDATE tenancy.subscriptions s
                SET plan = CASE p.code
                    WHEN 'FREE' THEN 0
                    WHEN 'PF_PLUS' THEN 1
                    WHEN 'BUSINESS' THEN 2
                    WHEN 'BUSINESS_PLUS' THEN 2
                    ELSE 0
                END
                FROM tenancy.plans p
                WHERE s.plan_id = p.id
            ");

            migrationBuilder.DropColumn(
                name: "cancel_at_period_end",
                schema: "tenancy",
                table: "subscriptions");

            migrationBuilder.DropColumn(
                name: "current_period_end_utc",
                schema: "tenancy",
                table: "subscriptions");

            migrationBuilder.DropColumn(
                name: "current_period_start_utc",
                schema: "tenancy",
                table: "subscriptions");

            migrationBuilder.DropColumn(
                name: "plan_id",
                schema: "tenancy",
                table: "subscriptions");

            migrationBuilder.DropColumn(
                name: "stripe_customer_id",
                schema: "tenancy",
                table: "subscriptions");

            migrationBuilder.DropColumn(
                name: "stripe_subscription_id",
                schema: "tenancy",
                table: "subscriptions");

            migrationBuilder.DropTable(
                name: "plan_entitlements",
                schema: "tenancy");

            migrationBuilder.DropTable(
                name: "plans",
                schema: "tenancy");
        }
    }
}
