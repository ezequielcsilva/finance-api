using Finance.Common.Domain;

namespace Finance.Modules.Ledger.Application.Ledgers.CreateLedger;

public interface ICommand<TResponse>
{
}

public interface ICommand : ICommand<Result>
{
}
