using Finance.Common.Domain;

namespace Finance.Modules.Ledger.Application.CreditCards.PayCreditCard;

public interface IPayCreditCardHandler
{
    Task<Result<Guid>> Handle(PayCreditCardCommand command, CancellationToken cancellationToken = default);
}
