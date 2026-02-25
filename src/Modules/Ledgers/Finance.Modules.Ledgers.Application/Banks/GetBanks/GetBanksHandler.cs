using Finance.Common.Application.Messaging;
using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Application.Banks.GetBanks;

public sealed class GetBanksHandler : IQueryHandler<GetBanksQuery, IReadOnlyList<BankResponse>>
{
    private readonly IBankRepository _repository;

    public GetBanksHandler(IBankRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<IReadOnlyList<BankResponse>>> Handle(GetBanksQuery request, CancellationToken cancellationToken)
    {
        IReadOnlyList<Domain.Bank> banks = await _repository.GetAllActiveAsync(cancellationToken);
        IReadOnlyList<BankResponse> response = banks
            .Select(b => new BankResponse(b.Id, b.Code, b.Name))
            .ToList();

        return Result.Success(response);
    }
}
