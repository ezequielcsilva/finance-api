using System.Data.Common;
using System.Diagnostics.Metrics;
using Dapper;
using Finance.Common.Application.Data;
using Finance.Modules.Ledgers.Application.Imports;
using Microsoft.Extensions.Hosting;

namespace Finance.Modules.Ledgers.Infrastructure.Operacional;

internal sealed class OperacionalMetricsReporter(
    IDbConnectionFactory dbConnectionFactory,
    IBackgroundImportQueue importQueue) : IHostedService
{
    private static readonly Meter Meter = new("Finance.Operacional", "1.0.0");
    private readonly IDbConnectionFactory _dbConnectionFactory = dbConnectionFactory;
    private readonly IBackgroundImportQueue _importQueue = importQueue;

    public Task StartAsync(CancellationToken cancellationToken)
    {
        Meter.CreateObservableGauge(
            "finance_api_outbox_pending",
            () => GetOutboxPendingCount(),
            unit: "{messages}",
            description: "Pending outbox messages");

        Meter.CreateObservableGauge(
            "finance_api_inbox_pending",
            () => GetLedgerInboxPendingCount(),
            unit: "{messages}",
            description: "Pending ledger inbox messages");

        Meter.CreateObservableGauge(
            "finance_api_analytics_inbox_pending",
            () => GetAnalyticsInboxPendingCount(),
            unit: "{messages}",
            description: "Pending analytics inbox messages");

        Meter.CreateObservableGauge<int>(
            "finance_api_import_queue_backlog",
            () => [new Measurement<int>(_importQueue.Count)],
            unit: "{items}",
            description: "Import queue backlog");

        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private IEnumerable<Measurement<int>> GetOutboxPendingCount()
    {
        DbConnection? connection = null;
        try
        {
            connection = _dbConnectionFactory.OpenConnectionAsync().AsTask().GetAwaiter().GetResult();
            int count = connection.ExecuteScalar<int>("SELECT COUNT(*) FROM ledger.outbox_messages WHERE processed_on_utc IS NULL");
            return [new Measurement<int>(count)];
        }
        catch
        {
            return [new Measurement<int>(-1)];
        }
        finally
        {
            connection?.Dispose();
        }
    }

    private IEnumerable<Measurement<int>> GetLedgerInboxPendingCount()
    {
        DbConnection? connection = null;
        try
        {
            connection = _dbConnectionFactory.OpenConnectionAsync().AsTask().GetAwaiter().GetResult();
            int count = connection.ExecuteScalar<int>("SELECT COUNT(*) FROM ledger.inbox_messages WHERE processed_on_utc IS NULL");
            return [new Measurement<int>(count)];
        }
        catch
        {
            return [new Measurement<int>(-1)];
        }
        finally
        {
            connection?.Dispose();
        }
    }

    private IEnumerable<Measurement<int>> GetAnalyticsInboxPendingCount()
    {
        DbConnection? connection = null;
        try
        {
            connection = _dbConnectionFactory.OpenConnectionAsync().AsTask().GetAwaiter().GetResult();
            int count = connection.ExecuteScalar<int>("SELECT COUNT(*) FROM analytics.inbox_messages WHERE processed_on_utc IS NULL");
            return [new Measurement<int>(count)];
        }
        catch
        {
            return [new Measurement<int>(-1)];
        }
        finally
        {
            connection?.Dispose();
        }
    }
}
