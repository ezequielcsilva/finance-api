using Finance.Common.Application.EventBus;
using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.CreditCards.Application.Cards;
using Finance.Modules.CreditCards.Application.Charges;
using Finance.Modules.CreditCards.Application.Statements;
using Finance.Modules.CreditCards.Domain.Payments;
using Finance.Modules.CreditCards.Application.Abstractions.Data;
using Finance.Modules.CreditCards.IntegrationEvents;
using MediatR;

namespace Finance.Modules.CreditCards.Application.Payments.PayCreditCard;

public sealed class PayCreditCardHandler(
    IEventBus eventBus,
    ICurrentTenant currentTenant,
    ICardRepository cardRepository,
    IStatementRepository statementRepository,
    IStatementResolver statementResolver,
    IChargeRepository chargeRepository,
    IPaymentRepository paymentRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<PayCreditCardCommand, Guid>
{
    public async Task<Result<Guid>> Handle(PayCreditCardCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();

        if (request.Amount <= 0)
        {
            return Result.Failure<Guid>(Error.Validation("PayCreditCard.InvalidAmount", "Amount must be greater than zero"));
        }

        Domain.Cards.Card? card = await cardRepository.FindByIdAsync(tenantId, request.CreditCardAccountId, cancellationToken);
        if (card is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Card.NotFound", "Card not found"));
        }

        IReadOnlyList<Domain.Statements.Statement> statements =
            await statementRepository.ListByCardAsync(tenantId, request.CreditCardAccountId, cancellationToken);

        Domain.Statements.Statement? statement = statements
            .Where(s => s.TotalCharges - s.TotalPayments > 0)
            .OrderBy(s => s.DueDate)
            .FirstOrDefault();

        statement ??= await statementResolver.GetOrCreateForCardAndOccurredAtAsync(card, request.OccurredAtUtc, cancellationToken);

        decimal balanceDue = statement.TotalCharges - statement.TotalPayments;
        if (request.Amount > balanceDue)
        {
            return Result.Failure<Guid>(Error.Validation(
                "PayCreditCard.AmountExceedsBalance",
                "Payment amount cannot exceed the statement balance. The statement includes only charges from its billing period."));
        }

        var paymentId = Guid.NewGuid();
        var transferGroupId = Guid.NewGuid();
        string? description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();

        var payment = new Payment(
            paymentId,
            tenantId,
            statement.Id,
            request.Amount,
            request.OccurredAtUtc,
            description,
            transferGroupId);

        statement.AddPayment(request.Amount);

        IReadOnlyList<Domain.Charges.Charge> charges =
            await chargeRepository.ListByStatementIdAsync(tenantId, statement.Id, cancellationToken);

        decimal available = statement.TotalPayments;
        foreach (Domain.Charges.Charge charge in charges
            .OrderBy(c => c.OccurredAtUtc)
            .ThenBy(c => c.InstallmentGroupId)
            .ThenBy(c => c.InstallmentIndex)
            .ThenBy(c => c.Id))
        {
            decimal due = Math.Abs(charge.Amount);
            if (available >= due)
            {
                charge.MarkPaid(request.OccurredAtUtc);
                available -= due;
                continue;
            }

            break;
        }

        await paymentRepository.AddAsync(payment, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var integrationEvent = new PaymentCreatedIntegrationEvent(
            tenantId,
            request.PaymentAccountId,
            request.Amount,
            request.OccurredAtUtc,
            description,
            request.IdempotencyKey);

        await eventBus.PublishAsync(integrationEvent, cancellationToken);

        return Result.Success(integrationEvent.Id);
    }
}
