using Finance.Modules.CreditCards.Infrastructure.Database;
using Finance.Modules.CreditCards.IntegrationEvents;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.CreditCards.Infrastructure.Charges;

internal sealed class CreditCardChargeReader(CreditCardsDbContext dbContext) : ICreditCardChargeReader
{
    public async Task<IReadOnlyList<CreditCardChargeDto>> GetByOccurredAtRangeAsync(
        Guid tenantId,
        Guid creditCardId,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken = default)
    {
        var fromUtc = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var toUtc = to.ToDateTime(new TimeOnly(23, 59, 59, 999), DateTimeKind.Utc);

        List<CreditCardChargeDto> result = await dbContext.Charges
            .Where(c => c.TenantId == tenantId
                && c.OccurredAtUtc >= fromUtc
                && c.OccurredAtUtc <= toUtc)
            .Join(
                dbContext.Statements,
                c => c.StatementId,
                s => s.Id,
                (c, s) => new { Charge = c, Statement = s })
            .Where(x => x.Statement.CardId == creditCardId)
            .OrderByDescending(x => x.Charge.OccurredAtUtc)
            .Select(x => new CreditCardChargeDto(
                x.Charge.Id,
                x.Charge.OccurredAtUtc,
                x.Charge.Amount,
                x.Charge.Description,
                x.Charge.CategoryId,
                x.Charge.Notes,
                x.Charge.InstallmentGroupId,
                x.Charge.InstallmentIndex,
                x.Charge.InstallmentCount))
            .ToListAsync(cancellationToken);

        return result;
    }
}
