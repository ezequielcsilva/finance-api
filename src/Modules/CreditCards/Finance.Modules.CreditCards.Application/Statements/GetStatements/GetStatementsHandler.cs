using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.CreditCards.Application.Cards;
using Finance.Modules.CreditCards.Application.Charges;

namespace Finance.Modules.CreditCards.Application.Statements.GetStatements;

public sealed class GetStatementsHandler : IQueryHandler<GetStatementsQuery, IReadOnlyList<StatementWithChargesDto>>
{
    private readonly ICardRepository _cardRepository;
    private readonly IStatementRepository _statementRepository;
    private readonly IChargeRepository _chargeRepository;
    private readonly ICurrentTenant _currentTenant;

    public GetStatementsHandler(
        ICardRepository cardRepository,
        IStatementRepository statementRepository,
        IChargeRepository chargeRepository,
        ICurrentTenant currentTenant)
    {
        _cardRepository = cardRepository;
        _statementRepository = statementRepository;
        _chargeRepository = chargeRepository;
        _currentTenant = currentTenant;
    }

    public async Task<Result<IReadOnlyList<StatementWithChargesDto>>> Handle(GetStatementsQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Domain.Cards.Card? card = await _cardRepository.FindByIdAsync(tenantId, request.CardId, cancellationToken);
        if (card is null)
        {
            return Result.Failure<IReadOnlyList<StatementWithChargesDto>>(Error.NotFound("Card.NotFound", "Card not found"));
        }

        IReadOnlyList<Domain.Statements.Statement> statements = await _statementRepository.ListByCardAsync(tenantId, request.CardId, cancellationToken);

        var result = new List<StatementWithChargesDto>();

        foreach (Domain.Statements.Statement stmt in statements)
        {
            IReadOnlyList<Domain.Charges.Charge> charges = await _chargeRepository.ListByStatementIdAsync(tenantId, stmt.Id, cancellationToken);

            var chargeDtos = charges
                .Select(c => new ChargeDto(
                    c.Id,
                    c.Amount,
                    c.Description,
                    c.OccurredAtUtc,
                    c.CategoryId,
                    c.Notes,
                    c.InstallmentGroupId,
                    c.InstallmentIndex,
                    c.InstallmentCount,
                    c.PaidAtUtc))
                .ToList();

            result.Add(new StatementWithChargesDto(
                stmt.Id,
                stmt.Year,
                stmt.Month,
                stmt.DueDate,
                stmt.Status,
                stmt.TotalCharges,
                stmt.TotalPayments,
                stmt.PeriodStartAtUtc,
                stmt.PeriodEndAtUtc,
                stmt.ClosingAtUtc,
                chargeDtos));
        }

        return Result.Success<IReadOnlyList<StatementWithChargesDto>>(result);
    }
}
