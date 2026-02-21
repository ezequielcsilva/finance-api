using Finance.Common.Domain;

namespace Finance.Modules.Ledger.Application.Accounts.CreateCreditCardAccount;

public interface ICreateCreditCardAccountHandler
{
    Task<Result<Guid>> Handle(CreateCreditCardAccountCommand command, CancellationToken cancellationToken = default);
}
