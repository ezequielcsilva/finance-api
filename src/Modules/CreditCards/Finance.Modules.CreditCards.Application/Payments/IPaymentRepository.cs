using Finance.Modules.CreditCards.Domain.Payments;

namespace Finance.Modules.CreditCards.Application.Payments;

public interface IPaymentRepository
{
    Task AddAsync(Payment payment, CancellationToken cancellationToken = default);
}
