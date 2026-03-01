using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Modules.Cash.Application.Abstractions.Data;
using Finance.Modules.Cash.Domain.Banks;

namespace Finance.Modules.Cash.Application.Banks.GetBanks;

public sealed class GetBanksHandler : IQueryHandler<GetBanksQuery, IReadOnlyList<BankResponse>>
{
    private readonly IBankRepository _repository;
    private readonly IBankSeeder _bankSeeder;

    public GetBanksHandler(IBankRepository repository, IBankSeeder bankSeeder)
    {
        _repository = repository;
        _bankSeeder = bankSeeder;
    }

    public async Task<Result<IReadOnlyList<BankResponse>>> Handle(GetBanksQuery request, CancellationToken cancellationToken)
    {
        await _bankSeeder.EnsureSeededAsync(cancellationToken);

        IReadOnlyList<Bank> banks = await _repository.GetAllActiveAsync(cancellationToken);
        IReadOnlyList<BankResponse> response = banks
            .Select(b => new BankResponse(
                b.Id,
                b.Code,
                b.Name,
                b.LogoUrl,
                b.LogoKey,
                b.BrandColor,
                b.CountryCode,
                b.DisplayName))
            .ToList();

        return Result.Success(response);
    }
}
