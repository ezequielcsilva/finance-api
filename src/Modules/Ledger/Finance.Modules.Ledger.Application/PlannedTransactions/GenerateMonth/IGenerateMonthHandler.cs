using Finance.Common.Domain;

namespace Finance.Modules.Ledger.Application.PlannedTransactions.GenerateMonth;

public interface IGenerateMonthHandler
{
    Task<Result<GenerateMonthResponse>> Handle(GenerateMonthCommand command, CancellationToken cancellationToken = default);
}
