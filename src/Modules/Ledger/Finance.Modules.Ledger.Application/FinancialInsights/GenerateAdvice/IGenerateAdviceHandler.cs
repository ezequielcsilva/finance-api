using Finance.Common.Domain;

namespace Finance.Modules.Ledger.Application.FinancialInsights.GenerateAdvice;

public interface IGenerateAdviceHandler
{
    Task<Result<GenerateAdviceResponse>> Handle(GenerateAdviceCommand command, CancellationToken cancellationToken = default);
}
