using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Application.Validation;
using Finance.Common.Domain;
using Finance.Modules.CreditCards.Application.Abstractions.Data;
using Finance.Modules.CreditCards.Domain.Cards;

namespace Finance.Modules.CreditCards.Application.Cards.UpdateCard;

public sealed class UpdateCardHandler : ICommandHandler<UpdateCardCommand>
{
    private readonly ICardRepository _cardRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly IBankExistenceValidator _bankValidator;

    public UpdateCardHandler(
        ICardRepository cardRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        IBankExistenceValidator bankValidator)
    {
        _cardRepository = cardRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _bankValidator = bankValidator;
    }

    public async Task<Result> Handle(UpdateCardCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Card? card = await _cardRepository.FindByIdAsync(tenantId, request.CardId, cancellationToken);

        if (card is null)
        {
            return Result.Failure(Error.NotFound("Card.NotFound", "Card not found"));
        }

        if (request.BankId.HasValue)
        {
            bool bankExists = await _bankValidator.ExistsAsync(request.BankId.Value, cancellationToken);
            if (!bankExists)
            {
                return Result.Failure(Error.NotFound("Bank.NotFound", "Bank not found"));
            }
        }

        string? currencyCode = string.IsNullOrWhiteSpace(request.CurrencyCode) ? null : request.CurrencyCode.Trim().ToUpperInvariant();
        if (currencyCode is not null && currencyCode.Length != 3)
        {
            return Result.Failure(Error.Validation("Card.InvalidCurrencyCode", "Currency code must be 3 characters"));
        }

        card.Update(
            request.Name?.Trim(),
            request.Color?.Trim(),
            TruncateOrNull(request.Last4, 4),
            TruncateOrNull(request.Network, 20),
            currencyCode,
            request.BankId);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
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
