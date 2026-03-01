using Finance.Common.Application.EventBus;
using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.CreditCards.IntegrationEvents;
using MediatR;

namespace Finance.Modules.CreditCards.Application.Payments.PayCreditCard;

public sealed class PayCreditCardHandler(
    IEventBus eventBus,
    ICurrentTenant currentTenant) : ICommandHandler<PayCreditCardCommand, Guid>
{
    public async Task<Result<Guid>> Handle(PayCreditCardCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();

        if (request.Amount <= 0)
        {
            return Result.Failure<Guid>(Error.Validation("PayCreditCard.InvalidAmount", "Amount must be greater than zero"));
        }

        var integrationEvent = new PaymentCreatedIntegrationEvent(
            tenantId,
            request.PaymentAccountId,
            request.Amount,
            request.OccurredAtUtc,
            string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            request.IdempotencyKey);

        await eventBus.PublishAsync(integrationEvent, cancellationToken);

        return Result.Success(integrationEvent.Id);
    }
}
