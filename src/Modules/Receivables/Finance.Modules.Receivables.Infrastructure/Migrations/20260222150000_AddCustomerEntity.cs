using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Receivables.Infrastructure.Migrations;

/// <inheritdoc />
public partial class AddCustomerEntity : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "customers",
            schema: "receivables",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_customers", x => x.id);
            });

        migrationBuilder.AddColumn<Guid>(
            name: "customer_id",
            schema: "receivables",
            table: "receivables",
            type: "uuid",
            nullable: true);

        migrationBuilder.Sql(@"
            INSERT INTO receivables.customers (id, tenant_id, name, created_at_utc)
            SELECT gen_random_uuid(), tenant_id, customer_name, NOW()
            FROM (SELECT DISTINCT tenant_id, customer_name FROM receivables.receivables) sub;

            UPDATE receivables.receivables r
            SET customer_id = c.id
            FROM receivables.customers c
            WHERE r.tenant_id = c.tenant_id AND r.customer_name = c.name;

            ALTER TABLE receivables.receivables ALTER COLUMN customer_id SET NOT NULL;

            ALTER TABLE receivables.receivables DROP COLUMN customer_name;
        ");

        migrationBuilder.CreateIndex(
            name: "ix_receivables_customer_id",
            schema: "receivables",
            table: "receivables",
            column: "customer_id");

        migrationBuilder.AddForeignKey(
            name: "fk_receivables_customers_customer_id",
            schema: "receivables",
            table: "receivables",
            column: "customer_id",
            principalSchema: "receivables",
            principalTable: "customers",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_receivables_customers_customer_id",
            schema: "receivables",
            table: "receivables");

        migrationBuilder.DropIndex(
            name: "ix_receivables_customer_id",
            schema: "receivables",
            table: "receivables");

        migrationBuilder.AddColumn<string>(
            name: "customer_name",
            schema: "receivables",
            table: "receivables",
            type: "character varying(500)",
            maxLength: 500,
            nullable: false,
            defaultValue: "");

        migrationBuilder.Sql(@"
            UPDATE receivables.receivables r
            SET customer_name = c.name
            FROM receivables.customers c
            WHERE r.customer_id = c.id;
        ");

        migrationBuilder.DropColumn(
            name: "customer_id",
            schema: "receivables",
            table: "receivables");

        migrationBuilder.DropTable(
            name: "customers",
            schema: "receivables");
    }
}
