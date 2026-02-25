using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional
#pragma warning disable CA1861 // Prefer static readonly fields for repeated arrays

namespace Finance.Modules.Ledgers.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class SeedMoreBrazilBanks : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            schema: "ledger",
            table: "banks",
            columns: new[] { "id", "code", "created_at_utc", "is_active", "name" },
            values: new object[,]
            {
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
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            schema: "ledger",
            table: "banks",
            keyColumn: "id",
            keyValue: new Guid("90000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                schema: "ledger",
                table: "banks",
                keyColumn: "id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                schema: "ledger",
                table: "banks",
                keyColumn: "id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000021"));

            migrationBuilder.DeleteData(
                schema: "ledger",
                table: "banks",
                keyColumn: "id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000041"));

            migrationBuilder.DeleteData(
                schema: "ledger",
                table: "banks",
                keyColumn: "id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000070"));

            migrationBuilder.DeleteData(
                schema: "ledger",
                table: "banks",
                keyColumn: "id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000085"));

            migrationBuilder.DeleteData(
                schema: "ledger",
                table: "banks",
                keyColumn: "id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000121"));

            migrationBuilder.DeleteData(
                schema: "ledger",
                table: "banks",
                keyColumn: "id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000133"));

            migrationBuilder.DeleteData(
                schema: "ledger",
                table: "banks",
                keyColumn: "id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000136"));

            migrationBuilder.DeleteData(
                schema: "ledger",
                table: "banks",
                keyColumn: "id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000197"));

            migrationBuilder.DeleteData(
                schema: "ledger",
                table: "banks",
                keyColumn: "id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000208"));

            migrationBuilder.DeleteData(
                schema: "ledger",
                table: "banks",
                keyColumn: "id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000212"));

            migrationBuilder.DeleteData(
                schema: "ledger",
                table: "banks",
                keyColumn: "id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000218"));

            migrationBuilder.DeleteData(
                schema: "ledger",
                table: "banks",
                keyColumn: "id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000246"));

            migrationBuilder.DeleteData(
                schema: "ledger",
                table: "banks",
                keyColumn: "id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000290"));

            migrationBuilder.DeleteData(
                schema: "ledger",
                table: "banks",
                keyColumn: "id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000318"));

            migrationBuilder.DeleteData(
                schema: "ledger",
                table: "banks",
                keyColumn: "id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000323"));

            migrationBuilder.DeleteData(
                schema: "ledger",
                table: "banks",
                keyColumn: "id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000336"));

            migrationBuilder.DeleteData(
                schema: "ledger",
                table: "banks",
                keyColumn: "id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000389"));

            migrationBuilder.DeleteData(
                schema: "ledger",
                table: "banks",
                keyColumn: "id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000422"));

            migrationBuilder.DeleteData(
                schema: "ledger",
                table: "banks",
                keyColumn: "id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000623"));

            migrationBuilder.DeleteData(
                schema: "ledger",
                table: "banks",
                keyColumn: "id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000633"));

            migrationBuilder.DeleteData(
                schema: "ledger",
                table: "banks",
                keyColumn: "id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000655"));

            migrationBuilder.DeleteData(
                schema: "ledger",
                table: "banks",
                keyColumn: "id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000707"));

            migrationBuilder.DeleteData(
                schema: "ledger",
                table: "banks",
                keyColumn: "id",
                keyValue: new Guid("90000000-0000-0000-0000-000000000748"));

        migrationBuilder.DeleteData(
            schema: "ledger",
            table: "banks",
            keyColumn: "id",
            keyValue: new Guid("90000000-0000-0000-0000-000000000756"));
    }
}
