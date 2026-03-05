using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Application.Validation;
using Finance.Common.Domain;
using Finance.Modules.CreditCards.Application.Abstractions.Data;
using Finance.Modules.CreditCards.Application.Cards;
using Finance.Modules.CreditCards.Application.Statements;
using Finance.Modules.CreditCards.Domain.Charges;
using Finance.Modules.CreditCards.Domain.Statements;

namespace Finance.Modules.CreditCards.Application.Charges.CreateParceledCharge;

public sealed class CreateParceledChargeHandler : ICommandHandler<CreateParceledChargeCommand, CreateParceledChargeResult>
{
    private readonly ICardRepository _cardRepository;
    private readonly IStatementRepository _statementRepository;
    private readonly IStatementResolver _statementResolver;
    private readonly IChargeRepository _chargeRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly ICategoryExistenceValidator _categoryValidator;

    public CreateParceledChargeHandler(
        ICardRepository cardRepository,
        IStatementRepository statementRepository,
        IStatementResolver statementResolver,
        IChargeRepository chargeRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        ICategoryExistenceValidator categoryValidator)
    {
        _cardRepository = cardRepository;
        _statementRepository = statementRepository;
        _statementResolver = statementResolver;
        _chargeRepository = chargeRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _categoryValidator = categoryValidator;
    }

    public async Task<Result<CreateParceledChargeResult>> Handle(CreateParceledChargeCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        if (request.CategoryId.HasValue && request.CategoryId.Value != Guid.Empty)
        {
            const int expenseType = 0; // CategoryType.Expense — categorias de saída compartilhadas com conta
            if (!await _categoryValidator.ExistsForTypeAsync(tenantId, request.CategoryId.Value, expenseType, cancellationToken))
            {
                return Result.Failure<CreateParceledChargeResult>(Error.Validation("Category.InvalidType", "Category must exist and be of type CreditCard for charges."));
            }
        }

        if (request.InstallmentCount < 2)
        {
            return Result.Failure<CreateParceledChargeResult>(
                Error.Validation("CreateParceledCharge.InvalidInstallmentCount", "Installment count must be at least 2"));
        }

        if (request.TotalAmount >= 0)
        {
            return Result.Failure<CreateParceledChargeResult>(
                Error.Validation("CreateParceledCharge.InvalidAmount", "Total amount must be negative (expense)"));
        }

        Domain.Cards.Card? card = await _cardRepository.FindByIdAsync(tenantId, request.CardId, cancellationToken);
        if (card is null)
        {
            return Result.Failure<CreateParceledChargeResult>(Error.NotFound("Card.NotFound", "Card not found"));
        }

        decimal totalAbs = Math.Abs(request.TotalAmount);
        if (card.CreditLimit.HasValue)
        {
            decimal usedBalance = await _statementRepository.GetUsedBalanceByCardAsync(tenantId, card.Id, cancellationToken);
            if (usedBalance + totalAbs > card.CreditLimit.Value)
            {
                return Result.Failure<CreateParceledChargeResult>(Error.Validation(
                    "CreateParceledCharge.CreditLimitExceeded",
                    "Parceled charge total would exceed the card's credit limit."));
            }
        }

        string? notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
        if (notes?.Length > 2000)
        {
            notes = notes[..2000];
        }

        var installmentGroupId = Guid.NewGuid();
        decimal perInstallment = Math.Round(totalAbs / request.InstallmentCount, 2);
        var chargeIds = new List<Guid>(request.InstallmentCount);

        for (int i = 1; i <= request.InstallmentCount; i++)
        {
            decimal installmentAmount = i < request.InstallmentCount
                ? -perInstallment
                : -(totalAbs - perInstallment * (request.InstallmentCount - 1));

            DateTime occurredAt = request.FirstOccurredAtUtc.AddMonths(i - 1);
            Statement statement = await _statementResolver.GetOrCreateForCardAndOccurredAtAsync(card, occurredAt, cancellationToken);

            var charge = new Charge(
                Guid.NewGuid(),
                tenantId,
                statement.Id,
                installmentAmount,
                request.Description?.Trim(),
                occurredAt,
                request.CategoryId,
                notes,
                installmentGroupId,
                i,
                request.InstallmentCount);

            statement.AddCharge(Math.Abs(installmentAmount));
            await _chargeRepository.AddAsync(charge, cancellationToken);
            chargeIds.Add(charge.Id);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new CreateParceledChargeResult(installmentGroupId, chargeIds));
    }
}
