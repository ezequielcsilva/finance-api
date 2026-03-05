using Finance.Modules.CreditCards.Infrastructure.Database;
using Finance.Modules.CreditCards.IntegrationEvents;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.CreditCards.Infrastructure.Payments;

internal sealed class CreditCardPaymentReader(CreditCardsDbContext dbContext) : ICreditCardPaymentReader
{
    public async Task<IReadOnlyList<CreditCardPaymentDto>> GetByCardAndOccurredAtRangeAsync(
        Guid tenantId,
        Guid creditCardId,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken = default)
    {
        var fromUtc = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var toUtc = to.ToDateTime(new TimeOnly(23, 59, 59, 999), DateTimeKind.Utc);

        List<CreditCardPaymentDto> result = await dbContext.Payments
            .Where(p => p.TenantId == tenantId && p.OccurredAtUtc >= fromUtc && p.OccurredAtUtc <= toUtc)
            .Join(
                dbContext.Statements,
                p => p.StatementId,
                s => s.Id,
                (p, s) => new { Payment = p, Statement = s })
            .Where(x => x.Statement.CardId == creditCardId)
            .OrderByDescending(x => x.Payment.OccurredAtUtc)
            .Select(x => new CreditCardPaymentDto(
                x.Payment.Id,
                x.Payment.OccurredAtUtc,
                x.Payment.Amount,
                x.Payment.Description,
                x.Payment.StatementId))
            .ToListAsync(cancellationToken);

        return result;
    }
}
