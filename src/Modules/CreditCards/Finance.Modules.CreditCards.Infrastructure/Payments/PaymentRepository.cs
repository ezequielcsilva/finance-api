using Finance.Modules.CreditCards.Application.Payments;
using Finance.Modules.CreditCards.Domain.Payments;
using Finance.Modules.CreditCards.Infrastructure.Database;

namespace Finance.Modules.CreditCards.Infrastructure.Payments;

internal sealed class PaymentRepository : IPaymentRepository
{
    private readonly CreditCardsDbContext _dbContext;

    public PaymentRepository(CreditCardsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Payment payment, CancellationToken cancellationToken = default)
    {
        await _dbContext.Payments.AddAsync(payment, cancellationToken);
    }
}
