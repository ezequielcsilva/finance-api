using System.Data.Common;
using Dapper;
using Finance.IntegrationTests.Abstractions;
using FluentAssertions;
using Npgsql;
using Xunit;

namespace Finance.IntegrationTests.Ddl;

/// <summary>
/// Testes de validação de DDL: schemas, tabelas, constraints, ausência de FK cross-schema.
/// </summary>
[Collection("Integration")]
public sealed class DdlValidationTests(FinanceApiFactory factory) : BaseIntegrationTest(factory)
{
    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Category", "DDL")]
    public async Task AllExpectedSchemas_Exist()
    {
        await Factory.SeedTestDataAsync();

        // Schemas criados pelas migrations do repo
        string[] expectedSchemas =
        [
            "tenancy", "cash", "taxonomy", "pockets",
            "common", "cash_recurring", "reporting",
            "attachments", "reminders", "imports"
        ];

        DbConnection connection = await DbConnectionFactory.OpenConnectionAsync();
        try
        {
            var schemas = (await connection.QueryAsync<string>(
                """
                SELECT nspname FROM pg_namespace
                WHERE nspname NOT LIKE 'pg_%' AND nspname <> 'information_schema'
                ORDER BY nspname
                """)).ToList();

            foreach (string schema in expectedSchemas)
            {
                schemas.Should().Contain(schema, "schema {0} deve existir", schema);
            }
        }
        finally
        {
            await connection.DisposeAsync();
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Category", "DDL")]
    public async Task CashModule_TablesExist_WithExpectedStructure()
    {
        await Factory.SeedTestDataAsync();

        string[] expectedCashTables = ["ledgers", "banks", "accounts", "transactions", "ledger_periods",
            "outbox_messages", "outbox_message_consumers", "inbox_messages", "inbox_message_consumers",
            "idempotency_keys"];

        DbConnection connection = await DbConnectionFactory.OpenConnectionAsync();
        try
        {
            var tables = (await connection.QueryAsync<(string schema, string table)>(
                """
                SELECT table_schema, table_name
                FROM information_schema.tables
                WHERE table_schema = 'cash' AND table_type = 'BASE TABLE'
                ORDER BY table_name
                """)).ToList();

            var tableNames = tables.Select(t => t.table).ToList();
            foreach (string expected in expectedCashTables)
            {
                tableNames.Should().Contain(expected, "cash.{0} deve existir", expected);
            }
        }
        finally
        {
            await connection.DisposeAsync();
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Category", "DDL")]
    public async Task TenancyModule_TablesExist()
    {
        await Factory.SeedTestDataAsync();

        string[] expectedTenancyTables = ["tenants", "memberships", "user_profiles", "subscriptions", "business_entities"];

        DbConnection connection = await DbConnectionFactory.OpenConnectionAsync();
        try
        {
            var tables = (await connection.QueryAsync<string>(
                """
                SELECT table_name
                FROM information_schema.tables
                WHERE table_schema = 'tenancy' AND table_type = 'BASE TABLE'
                ORDER BY table_name
                """)).ToList();

            foreach (string expected in expectedTenancyTables)
            {
                tables.Should().Contain(expected, "tenancy.{0} deve existir", expected);
            }
        }
        finally
        {
            await connection.DisposeAsync();
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Category", "DDL")]
    public async Task NoCrossSchemaForeignKeys_Exist()
    {
        await Factory.SeedTestDataAsync();

        DbConnection connection = await DbConnectionFactory.OpenConnectionAsync();
        try
        {
            var crossSchemaFks = (await connection.QueryAsync<CrossSchemaFkRow>(
                """
                SELECT
                  con.conname AS constraint_name,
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
                  AND ns_ref.nspname NOT IN ('pg_catalog', 'information_schema')
                """)).ToList();

            crossSchemaFks.Should().BeEmpty(
                "não deve haver FK física entre schemas de módulos diferentes. Encontradas: {0}",
                string.Join("; ", crossSchemaFks.Select(f =>
                    $"{f.src_schema}.{f.src_table} -> {f.ref_schema}.{f.ref_table}")));
        }
        finally
        {
            await connection.DisposeAsync();
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Category", "DDL")]
    public async Task CashAccounts_HasCheckConstraint_ForAccountType()
    {
        await Factory.SeedTestDataAsync();

        DbConnection connection = await DbConnectionFactory.OpenConnectionAsync();
        try
        {
            var checkConstraints = (await connection.QueryAsync<string>(
                """
                SELECT conname FROM pg_constraint
                WHERE conrelid = 'cash.accounts'::regclass AND contype = 'c'
                """)).ToList();

            checkConstraints.Should().Contain(
                c => c != null && c.Contains("account_type", StringComparison.OrdinalIgnoreCase),
                "cash.accounts deve ter constraint CHECK para account_type");
        }
        finally
        {
            await connection.DisposeAsync();
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    [Trait("Category", "DDL")]
    public async Task CashTransactions_HasCheckConstraint_AmountNotZero()
    {
        await Factory.SeedTestDataAsync();

        DbConnection connection = await DbConnectionFactory.OpenConnectionAsync();
        try
        {
            var checkConstraints = (await connection.QueryAsync<string>(
                """
                SELECT pg_get_constraintdef(oid) FROM pg_constraint
                WHERE conrelid = 'cash.transactions'::regclass AND contype = 'c'
                """)).ToList();

            string allChecks = string.Join(" ", checkConstraints);
            allChecks.Should().Contain("amount", "cash.transactions deve ter constraint envolvendo amount");
        }
        finally
        {
            await connection.DisposeAsync();
        }
    }

    private sealed record CrossSchemaFkRow(
        string constraint_name,
        string src_schema,
        string src_table,
        string ref_schema,
        string ref_table);
}
