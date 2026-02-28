using System.Text.Json;
using Finance.Modules.Ledgers.IntegrationEvents;
using Finance.Modules.Tenants.Application.Webhooks;
using Finance.Modules.Tenants.Domain;
using Finance.Modules.Tenants.IntegrationEvents;
using MassTransit;

namespace Finance.Modules.Tenants.Infrastructure.Webhooks;

internal sealed class TransactionCreatedWebhookConsumer(IWebhookEnqueueService enqueueService) : IConsumer<TransactionCreatedIntegrationEvent>
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    public async Task Consume(ConsumeContext<TransactionCreatedIntegrationEvent> context)
    {
        TransactionCreatedIntegrationEvent e = context.Message;
        string payload = JsonSerializer.Serialize(new
        {
            e.TenantId,
            e.TransactionId,
            e.AccountId,
            e.LedgerId,
            e.LedgerName,
            e.LedgerType,
            e.Amount,
            e.OccurredAtUtc
        }, JsonOptions);

        await enqueueService.EnqueueAsync(e.TenantId, WebhookEventTypes.TransactionCreated, payload, context.CancellationToken).ConfigureAwait(false);
    }
}

internal sealed class BillCreatedWebhookConsumer(IWebhookEnqueueService enqueueService) : IConsumer<BillCreatedIntegrationEvent>
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    public async Task Consume(ConsumeContext<BillCreatedIntegrationEvent> context)
    {
        BillCreatedIntegrationEvent e = context.Message;
        string payload = JsonSerializer.Serialize(new
        {
            e.TenantId,
            e.BillId,
            e.Amount,
            e.DueDay,
            e.Frequency
        }, JsonOptions);

        await enqueueService.EnqueueAsync(e.TenantId, WebhookEventTypes.BillCreated, payload, context.CancellationToken).ConfigureAwait(false);
    }
}

internal sealed class LedgerCreatedWebhookConsumer(IWebhookEnqueueService enqueueService) : IConsumer<LedgerCreatedIntegrationEvent>
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    public async Task Consume(ConsumeContext<LedgerCreatedIntegrationEvent> context)
    {
        LedgerCreatedIntegrationEvent e = context.Message;
        string payload = JsonSerializer.Serialize(new
        {
            e.TenantId,
            e.LedgerId,
            e.LedgerName,
            e.LedgerType
        }, JsonOptions);

        await enqueueService.EnqueueAsync(e.TenantId, WebhookEventTypes.LedgerCreated, payload, context.CancellationToken).ConfigureAwait(false);
    }
}

internal sealed class TenantCreatedWebhookConsumer(IWebhookEnqueueService enqueueService) : IConsumer<TenantCreatedIntegrationEvent>
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    public async Task Consume(ConsumeContext<TenantCreatedIntegrationEvent> context)
    {
        TenantCreatedIntegrationEvent e = context.Message;
        string payload = JsonSerializer.Serialize(new
        {
            e.TenantId,
            e.Name,
            e.Plan
        }, JsonOptions);

        await enqueueService.EnqueueAsync(e.TenantId, WebhookEventTypes.TenantCreated, payload, context.CancellationToken).ConfigureAwait(false);
    }
}

internal sealed class PlannedTransactionScheduledWebhookConsumer(IWebhookEnqueueService enqueueService) : IConsumer<PlannedTransactionScheduledIntegrationEvent>
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    public async Task Consume(ConsumeContext<PlannedTransactionScheduledIntegrationEvent> context)
    {
        PlannedTransactionScheduledIntegrationEvent e = context.Message;
        string payload = JsonSerializer.Serialize(new
        {
            e.TenantId,
            e.PlannedTransactionId,
            e.PlannedDate,
            e.Amount,
            e.Status
        }, JsonOptions);

        await enqueueService.EnqueueAsync(e.TenantId, WebhookEventTypes.PlannedTransactionScheduled, payload, context.CancellationToken).ConfigureAwait(false);
    }
}
