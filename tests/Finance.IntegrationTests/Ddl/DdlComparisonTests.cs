using System.Data.Common;
using System.Text;
using Dapper;
using Finance.IntegrationTests.Abstractions;
using FluentAssertions;
using Xunit;

namespace Finance.IntegrationTests.Ddl;

/// <summary>
/// Compara o schema gerado pelas migrations com o DDL esperado (docs/DDL_EXPECTED.sql).
/// Gera docs/DDL_DIFF_REPORT.md e falha se houver divergências críticas.
/// </summary>
[Collection("Integration")]
public sealed class DdlComparisonTests(FinanceApiFactory factory) : BaseIntegrationTest(factory)
{
    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Category", "DDL")]
    public async Task MigrationsVsExpected_ExtractAndCompareSchema()
    {
        await Factory.SeedTestDataAsync();

        DbConnection connection = await DbConnectionFactory.OpenConnectionAsync();

        var report = new StringBuilder();
        report.AppendLine("# DDL Diff Report — Migrations vs DDL_EXPECTED.sql");
        report.AppendLine();
        report.AppendLine($"Gerado em: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}Z");
        report.AppendLine();

        try
        {
            // 1. Schemas existentes
            var actualSchemas = (await connection.QueryAsync<string>(
                """
                SELECT nspname FROM pg_namespace
                WHERE nspname NOT LIKE 'pg_%' AND nspname <> 'information_schema'
                ORDER BY nspname
                """)).ToList();

            string[] expectedSchemas = ["tenancy", "cash", "taxonomy", "pockets", "budgets", "reporting", "common", "attachments", "reminders", "imports"];
            var missingSchemas = expectedSchemas.Except(actualSchemas).ToList();
            var extraSchemas = actualSchemas.Except(expectedSchemas).ToList();

            report.AppendLine("## 1. Schemas");
            report.AppendLine();
            report.AppendLine("| Esperado (plano) | Repo (migrations) | Status |");
            report.AppendLine("|------------------|--------------------|--------|");

            foreach (string s in expectedSchemas)
            {
                bool exists = actualSchemas.Contains(s);
                string status = exists ? "OK" : "FALTA";
                report.AppendLine($"| {s} | {(exists ? s : "-")} | {status} |");
            }

            if (extraSchemas.Count > 0)
            {
                report.AppendLine();
                report.AppendLine("**Schemas extras no repo (não no plano):** " + string.Join(", ", extraSchemas));
                report.AppendLine("- `analytics` = Reporting (plano usa `reporting.*`)");
                report.AppendLine("- `cash_recurring` = placeholder Fase 3");
            }

            report.AppendLine();

            // 2. FK cross-schema
            var crossSchemaFks = (await connection.QueryAsync<dynamic>(
                """
                SELECT
                  ns_src.nspname AS src_schema,
                  cls_src.relname AS src_table,
                  ns_ref.nspname AS ref_schema,
                  cls_ref.relname AS ref_table
                FROM pg_constraint con
                JOIN pg_class cls_src ON cls_src.oid = con.conrelid
                JOIN pg_namespace ns_src ON ns_src.oid = cls_src.relnamespace
                JOIN pg_class cls_ref ON cls_ref.oid = con.confrelid
                JOIN pg_namespace ns_ref ON ns_ref.oid = cls_ref.relnamespace
                WHERE con.contype = 'f'
                  AND ns_src.nspname <> ns_ref.nspname
                  AND ns_src.nspname NOT IN ('pg_catalog', 'information_schema')
                """)).ToList();

            report.AppendLine("## 2. FK Cross-Schema");
            report.AppendLine();
            if (crossSchemaFks.Count == 0)
            {
                report.AppendLine("Nenhuma FK cross-schema encontrada (conforme plano).");
            }
            else
            {
                report.AppendLine("**Violação:** FK entre schemas de módulos diferentes.");
                foreach (dynamic fk in crossSchemaFks)
                {
                    report.AppendLine($"- {fk.src_schema}.{fk.src_table} -> {fk.ref_schema}.{fk.ref_table}");
                }
            }

            report.AppendLine();

            // 3. Tabelas por schema
            report.AppendLine("## 3. Tabelas por schema");
            report.AppendLine();

            foreach (string schema in actualSchemas.OrderBy(x => x))
            {
                var tables = (await connection.QueryAsync<string>(
                    "SELECT table_name FROM information_schema.tables WHERE table_schema = @schema AND table_type = 'BASE TABLE' ORDER BY table_name",
                    new { schema })).ToList();
                report.AppendLine($"### {schema}");
                report.AppendLine(string.Join(", ", tables));
                report.AppendLine();
            }

            // 4. Tenancy: FKs memberships/subscriptions -> tenants
            var tenancyFks = (await connection.QueryAsync<dynamic>(
                """
                SELECT conname, conrelid::regclass::text AS from_table, confrelid::regclass::text AS to_table
                FROM pg_constraint
                WHERE contype = 'f'
                  AND conrelid::regclass::text LIKE 'tenancy.%'
                """)).ToList();

            report.AppendLine("## 4. Tenancy — FKs internas");
            report.AppendLine();
            bool tenancyMembershipsHasFk = tenancyFks.Any(f => f.from_table?.ToString()?.Contains("memberships") == true);
            bool tenancySubscriptionsHasFk = tenancyFks.Any(f => f.from_table?.ToString()?.Contains("subscriptions") == true);
            report.AppendLine($"- memberships -> tenants: {(tenancyMembershipsHasFk ? "OK" : "FALTA (plano exige)")}");
            report.AppendLine($"- subscriptions -> tenants: {(tenancySubscriptionsHasFk ? "OK" : "FALTA (plano exige)")}");

            // Persistir relatório
            string reportPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "..", "..", "..", "..", "docs", "DDL_DIFF_REPORT.md");
            string fullPath = Path.GetFullPath(reportPath);
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
            await File.WriteAllTextAsync(fullPath, report.ToString());

            // Asserção: não pode haver FK cross-schema
            crossSchemaFks.Should().BeEmpty(
                "não deve haver FK física entre schemas. Ver docs/DDL_DIFF_REPORT.md");
        }
        finally
        {
            await connection.DisposeAsync();
        }
    }
}
