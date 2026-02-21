using Finance.Common.Domain;

namespace Finance.Modules.Ledger.Application.Transfers.CreateTransferPjToPf;

public interface ICreateTransferPjToPfHandler
{
    Task<Result<Guid>> Handle(CreateTransferPjToPfCommand command, CancellationToken cancellationToken);
}
