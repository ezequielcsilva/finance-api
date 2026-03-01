using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.CreditCards.Application.Abstractions.Data;
using Finance.Modules.CreditCards.Application.Cards;
using Finance.Modules.CreditCards.Application.Statements;
using Finance.Modules.CreditCards.Domain.Charges;
using Finance.Modules.CreditCards.Domain.Statements;

namespace Finance.Modules.CreditCards.Application.Charges.CreateCharge;

public sealed class CreateChargeHandler : ICommandHandler<CreateChargeCommand, Guid>
{
    private readonly ICardRepository _cardRepository;
    private readonly IStatementResolver _statementResolver;
    private readonly IChargeRepository _chargeRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public CreateChargeHandler(
        ICardRepository cardRepository,
        IStatementResolver statementResolver,
        IChargeRepository chargeRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _cardRepository = cardRepository;
        _statementResolver = statementResolver;
        _chargeRepository = chargeRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result<Guid>> Handle(CreateChargeCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        if (request.Amount > 0)
        {
            return Result.Failure<Guid>(Error.Validation("Charge.InvalidAmount", "Charge amount must be <= 0"));
        }

        Domain.Cards.Card? card = await _cardRepository.FindByIdAsync(tenantId, request.CardId, cancellationToken);
        if (card is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Card.NotFound", "Card not found"));
        }

        Statement statement = await _statementResolver.GetOrCreateForCardAndOccurredAtAsync(card, request.OccurredAtUtc, cancellationToken);

        string? notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
        if (notes?.Length > 2000)
        {
            notes = notes[..2000];
        }

        var charge = new Charge(
            Guid.NewGuid(),
            tenantId,
            statement.Id,
            request.Amount,
            request.Description?.Trim(),
            request.OccurredAtUtc,
            request.CategoryId,
            notes,
            request.InstallmentGroupId,
            request.InstallmentIndex,
            request.InstallmentCount);

        statement.AddCharge(Math.Abs(request.Amount));

        await _chargeRepository.AddAsync(charge, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(charge.Id);
    }
}
