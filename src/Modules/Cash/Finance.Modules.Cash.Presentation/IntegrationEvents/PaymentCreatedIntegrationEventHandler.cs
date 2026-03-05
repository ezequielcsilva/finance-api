using Finance.Common.Application.EventBus;
using Finance.Common.Application.Tenancy;
using Finance.Common.Application.Validation;
using Finance.Modules.Cash.Application.Abstractions.Data;
using Finance.Modules.Cash.Application.PocketTransfers;
using Finance.Modules.Cash.Domain.Transactions;
using Finance.Modules.CreditCards.IntegrationEvents;

namespace Finance.Modules.Cash.Presentation.IntegrationEvents;

internal sealed class PaymentCreatedIntegrationEventHandler(
    IScopedTenantContext scopedTenantContext,
    ITransactionRepository transactionRepository,
    IUnitOfWork unitOfWork,
    ICashIdempotencyKeyStore idempotencyStore,
    IDefaultCategoryResolver categoryResolver) : IIntegrationEventHandler<PaymentCreatedIntegrationEvent>
{
    private const string Scope = "credit_card_payment";

    public Task Handle(IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default) =>
        Handle((PaymentCreatedIntegrationEvent)integrationEvent, cancellationToken);

    public async Task Handle(PaymentCreatedIntegrationEvent e, CancellationToken cancellationToken = default)
    {
        scopedTenantContext.Set(e.TenantId);

        string idempotencyKey = !string.IsNullOrEmpty(e.IdempotencyKey) ? e.IdempotencyKey : e.Id.ToString();
        if (await idempotencyStore.ExistsAsync(e.TenantId, idempotencyKey, Scope, cancellationToken))
        {
            return;
        }

        string description = string.IsNullOrWhiteSpace(e.Description) ? "Pagamento fatura cartão" : e.Description;
        Guid? categoryId = await categoryResolver.ResolveAsync(e.TenantId, "Transferências", "Pagamento Fatura Cartão", 0, cancellationToken);

        var debit = Transaction.Create(
            e.TenantId,
            e.PaymentAccountId,
            -e.Amount,
            description,
            e.OccurredAtUtc,
            categoryId,
            null);

        await transactionRepository.AddAsync(debit, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        string responseJson = System.Text.Json.JsonSerializer.Serialize(new { TransactionId = debit.Id });
        await idempotencyStore.AddAsync(e.TenantId, idempotencyKey, Scope, responseJson, cancellationToken);
    }
}
