using Finance.Modules.CreditCards.Domain.Cards;

namespace Finance.Modules.CreditCards.Application.Cards;

public interface ICardRepository
{
    Task AddAsync(Card card, CancellationToken cancellationToken = default);

    Task<Card?> FindByIdAsync(Guid tenantId, Guid cardId, CancellationToken cancellationToken = default);

    /// <summary>Finds card scoped by ledger. Returns null if card belongs to another ledger.</summary>
    Task<Card?> FindByIdAndLedgerAsync(Guid tenantId, Guid ledgerId, Guid cardId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Card>> ListByLedgerAsync(Guid tenantId, Guid ledgerId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Card>> ListForTenantAsync(Guid tenantId, Guid? ledgerId, CancellationToken cancellationToken = default);
}
