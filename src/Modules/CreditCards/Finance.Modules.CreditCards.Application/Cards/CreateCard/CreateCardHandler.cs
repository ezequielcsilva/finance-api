using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Application.Validation;
using Finance.Common.Domain;
using Finance.Modules.CreditCards.Application.Abstractions.Data;
using Finance.Modules.CreditCards.Domain.Cards;

namespace Finance.Modules.CreditCards.Application.Cards.CreateCard;

public sealed class CreateCardHandler : ICommandHandler<CreateCardCommand, Guid>
{
    private readonly ICardRepository _cardRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly ILedgerExistenceValidator _ledgerValidator;
    private readonly IAccountExistenceValidator _accountValidator;
    private readonly IBankExistenceValidator _bankValidator;

    public CreateCardHandler(
        ICardRepository cardRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        ILedgerExistenceValidator ledgerValidator,
        IAccountExistenceValidator accountValidator,
        IBankExistenceValidator bankValidator)
    {
        _cardRepository = cardRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _ledgerValidator = ledgerValidator;
        _accountValidator = accountValidator;
        _bankValidator = bankValidator;
    }

    public async Task<Result<Guid>> Handle(CreateCardCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result.Failure<Guid>(Error.Validation("Card.NameRequired", "Card name is required"));
        }

        if (request.ClosingDay is < 1 or > 31)
        {
            return Result.Failure<Guid>(Error.Validation("Card.InvalidClosingDay", "Closing day must be between 1 and 31"));
        }

        if (request.DueDay is < 1 or > 31)
        {
            return Result.Failure<Guid>(Error.Validation("Card.InvalidDueDay", "Due day must be between 1 and 31"));
        }

        bool ledgerExists = await _ledgerValidator.ExistsAsync(tenantId, request.LedgerId, cancellationToken);
        if (!ledgerExists)
        {
            return Result.Failure<Guid>(Error.NotFound("Ledger.NotFound", "Ledger not found"));
        }

        bool accountExists = await _accountValidator.ExistsAsync(tenantId, request.PaymentAccountId, cancellationToken);
        if (!accountExists)
        {
            return Result.Failure<Guid>(Error.NotFound("Account.NotFound", "Payment account not found"));
        }

        if (request.BankId.HasValue)
        {
            bool bankExists = await _bankValidator.ExistsAsync(request.BankId.Value, cancellationToken);
            if (!bankExists)
            {
                return Result.Failure<Guid>(Error.NotFound("Bank.NotFound", "Bank not found"));
            }
        }

        string currencyCode = string.IsNullOrWhiteSpace(request.CurrencyCode) ? "BRL" : request.CurrencyCode.Trim().ToUpperInvariant();
        if (currencyCode.Length != 3)
        {
            return Result.Failure<Guid>(Error.Validation("Card.InvalidCurrencyCode", "Currency code must be 3 characters"));
        }

        var card = new Card(
            Guid.NewGuid(),
            tenantId,
            request.LedgerId,
            request.Name.Trim(),
            request.ClosingDay,
            request.DueDay,
            request.PaymentAccountId,
            request.CreditLimit,
            TruncateOrNull(request.Color, 7),
            TruncateOrNull(request.Last4, 4),
            TruncateOrNull(request.Network, 20),
            currencyCode,
            request.BankId);

        await _cardRepository.AddAsync(card, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(card.Id);
    }

    private static string? TruncateOrNull(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        string t = value!.Trim();
        return t.Length > maxLength ? t[..maxLength] : t;
    }
}