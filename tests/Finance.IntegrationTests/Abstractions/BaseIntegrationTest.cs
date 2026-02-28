using System.Data.Common;
using Dapper;
using Finance.Common.Application.Data;
using Finance.IntegrationTests;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Finance.IntegrationTests.Abstractions;

/// <summary>
/// Base para testes de integração no padrão Evently.
/// Expõe HttpClient (com tenant), DbConnectionFactory e CleanLedgerInboxOutboxAsync.
/// </summary>
[Collection("Integration")]
public abstract class BaseIntegrationTest : IDisposable
{
    private readonly IServiceScope _scope;

    protected BaseIntegrationTest(FinanceApiFactory factory)
    {
        _scope = factory.Services.CreateScope();
        Factory = factory;
        HttpClient = factory.CreateClient();
        HttpClient.DefaultRequestHeaders.Add("X-Tenant-Id", FinanceApiFactory.TestTenantId.ToString());
        DbConnectionFactory = _scope.ServiceProvider.GetRequiredService<IDbConnectionFactory>();
    }

    protected FinanceApiFactory Factory { get; }
    protected HttpClient HttpClient { get; }
    protected IDbConnectionFactory DbConnectionFactory { get; }

    /// <summary>
    /// Limpa inbox/outbox do ledger para evitar poluição entre testes (padrão Evently).
    /// Chamar no início de testes que inserem em inbox ou dependem de estado limpo.
    /// </summary>
    protected async Task CleanLedgerInboxOutboxAsync()
    {
        DbConnection connection = await DbConnectionFactory.OpenConnectionAsync();
        try
        {
            await connection.ExecuteAsync(
            """
            DELETE FROM ledger.inbox_message_consumers;
            DELETE FROM ledger.inbox_messages;
            DELETE FROM ledger.outbox_message_consumers;
            DELETE FROM ledger.outbox_messages;
            """);
        }
        finally
        {
            await connection.DisposeAsync();
        }
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            _scope.Dispose();
            HttpClient.Dispose();
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
