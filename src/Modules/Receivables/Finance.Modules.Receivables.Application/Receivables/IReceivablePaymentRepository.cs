using Finance.Modules.Receivables.Domain.Receivables;

namespace Finance.Modules.Receivables.Application.Receivables;

public interface IReceivablePaymentRepository
{
    Task AddAsync(ReceivablePayment payment, CancellationToken cancellationToken = default);
}
