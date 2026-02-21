using Finance.Common.Domain;

namespace Finance.Modules.Ledger.Application.Accounts.CreateAccount;

public interface ICreateAccountHandler
{
    Task<Result<Guid>> Handle(CreateAccountCommand command, CancellationToken cancellationToken);
}
