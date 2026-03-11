using System.Data.Common;
using Dapper;
using Finance.Common.Application.Data;
using Finance.IntegrationTests;
using Finance.Modules.Cash.Infrastructure.Inbox;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Finance.IntegrationTests.Abstractions;

/// <summary>
/// Base para testes de integração no padrão Evently.
/// Expõe HttpClient (com tenant), DbConnectionFactory, CleanLedgerInboxOutboxAsync e ProcessCashInboxAsync.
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
    /// Sets X-Ledger-Id header for ledger-scoped endpoints (GetTransaction, GetAccount, GetCard, etc.).
    /// Call after creating a ledger. Remove with ClearLedger() when switching ledgers in the same test.
    /// </summary>
    protected void SetLedger(Guid ledgerId)
    {
        HttpClient.DefaultRequestHeaders.Remove("X-Ledger-Id");
        HttpClient.DefaultRequestHeaders.Add("X-Ledger-Id", ledgerId.ToString());
    }

    /// <summary>Removes X-Ledger-Id header.</summary>
    protected void ClearLedger()
    {
        HttpClient.DefaultRequestHeaders.Remove("X-Ledger-Id");
    }

    /// <summary>
    /// Processa mensagens pendentes do inbox do Cash de forma síncrona.
    /// Usado por testes de deposit/withdraw para validar end-to-end após 202 Accepted.
    /// Aguarda MassTransit entregar (até 500ms) e então processa em loop até inbox vazio.
    /// </summary>
    protected async Task ProcessCashInboxAsync(CancellationToken cancellationToken = default)
    {
        var processor = _scope.ServiceProvider.GetRequiredService<ICashInboxProcessor>();

        // Dar tempo para MassTransit (in-memory) entregar ao consumer e gravar no inbox
        await Task.Delay(150, cancellationToken);

        for (int i = 0; i < 15; i++)
        {
            int processed = await processor.ProcessPendingBatchAsync(cancellationToken);
            if (processed == 0)
            {
                return;
            }

            await Task.Delay(50, cancellationToken);
        }
    }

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
            DELETE FROM cash.inbox_message_consumers;
            DELETE FROM cash.inbox_messages;
            DELETE FROM cash.outbox_message_consumers;
            DELETE FROM cash.outbox_messages;
            DELETE FROM pockets.inbox_message_consumers;
            DELETE FROM pockets.inbox_messages;
            DELETE FROM pockets.outbox_message_consumers;
            DELETE FROM pockets.outbox_messages;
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
