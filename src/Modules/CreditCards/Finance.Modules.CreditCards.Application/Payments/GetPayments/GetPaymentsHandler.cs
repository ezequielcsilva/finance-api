using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.CreditCards.Application.Cards;
using Finance.Modules.CreditCards.IntegrationEvents;
using MediatR;

namespace Finance.Modules.CreditCards.Application.Payments.GetPayments;

public sealed class GetPaymentsHandler : IQueryHandler<GetPaymentsQuery, IReadOnlyList<PaymentDto>>
{
    private readonly ICardRepository _cardRepository;
    private readonly ICreditCardPaymentReader _paymentReader;
    private readonly ICurrentTenant _currentTenant;

    public GetPaymentsHandler(
        ICardRepository cardRepository,
        ICreditCardPaymentReader paymentReader,
        ICurrentTenant currentTenant)
    {
        _cardRepository = cardRepository;
        _paymentReader = paymentReader;
        _currentTenant = currentTenant;
    }

    public async Task<Result<IReadOnlyList<PaymentDto>>> Handle(GetPaymentsQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Domain.Cards.Card? card = await _cardRepository.FindByIdAsync(tenantId, request.CardId, cancellationToken);
        if (card is null)
        {
            return Result.Failure<IReadOnlyList<PaymentDto>>(Error.NotFound("Card.NotFound", "Card not found"));
        }

        (DateOnly from, DateOnly to) = ResolveDateRange(request.From, request.To);

        IReadOnlyList<CreditCardPaymentDto> payments = await _paymentReader
            .GetByCardAndOccurredAtRangeAsync(tenantId, request.CardId, from, to, cancellationToken);

        IEnumerable<CreditCardPaymentDto> filtered = payments;
        if (request.StatementId.HasValue)
        {
            filtered = filtered.Where(p => p.StatementId == request.StatementId.Value);
        }

        var dtos = filtered
            .Select(p => new PaymentDto(p.Id, p.StatementId, p.Amount, p.OccurredAtUtc, p.Description))
            .ToList();

        return Result.Success<IReadOnlyList<PaymentDto>>(dtos);
    }

    private static (DateOnly from, DateOnly to) ResolveDateRange(DateOnly? from, DateOnly? to)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        DateOnly fromDate = from ?? today.AddYears(-2);
        DateOnly toDate = to ?? today;
        return (fromDate, toDate);
    }
}
