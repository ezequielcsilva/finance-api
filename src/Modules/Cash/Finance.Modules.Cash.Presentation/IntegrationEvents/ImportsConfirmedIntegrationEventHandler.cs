using Finance.Common.Application.EventBus;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Cash.Application.Abstractions.Data;
using Finance.Modules.Cash.Application.PocketTransfers;
using Finance.Modules.Cash.Domain.Transactions;
using Finance.Modules.Imports.IntegrationEvents;

namespace Finance.Modules.Cash.Presentation.IntegrationEvents;

internal sealed class ImportsConfirmedIntegrationEventHandler(
    IScopedTenantContext scopedTenantContext,
    ITransactionRepository transactionRepository,
    IUnitOfWork unitOfWork,
    ICashIdempotencyKeyStore idempotencyStore) : IIntegrationEventHandler<ImportsConfirmedIntegrationEvent>
{
    private const string Scope = "import_confirmed";

    public Task Handle(IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default) =>
        Handle((ImportsConfirmedIntegrationEvent)integrationEvent, cancellationToken);

    public async Task Handle(ImportsConfirmedIntegrationEvent e, CancellationToken cancellationToken = default)
    {
        if (e.DestinationType != ImportDestinationType.Account)
        {
            return;
        }

        scopedTenantContext.Set(e.TenantId);

        string idempotencyKey = !string.IsNullOrEmpty(e.IdempotencyKey)
            ? e.IdempotencyKey
            : e.JobId.ToString();

        if (await idempotencyStore.ExistsAsync(e.TenantId, idempotencyKey, Scope, cancellationToken))
        {
            return;
        }

        foreach (ImportItemDto item in e.Items)
        {
            string description = string.IsNullOrWhiteSpace(item.Description) ? "Importação" : item.Description;

            var transaction = Transaction.Create(
                e.TenantId,
                e.DestinationId,
                item.Amount,
                description,
                item.Date,
                item.CategoryId,
                null);

            await transactionRepository.AddAsync(transaction, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        string responseJson = System.Text.Json.JsonSerializer.Serialize(new { e.JobId });
        await idempotencyStore.AddAsync(e.TenantId, idempotencyKey, Scope, responseJson, cancellationToken);
    }
}
