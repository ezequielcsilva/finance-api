using Finance.Common.Domain;

namespace Finance.Modules.Ledger.Application.Ledgers.CreateLedger;

public interface ICreateLedgerHandler
{
    Task<Result<Guid>> Handle(CreateLedgerCommand command, CancellationToken cancellationToken);
}
