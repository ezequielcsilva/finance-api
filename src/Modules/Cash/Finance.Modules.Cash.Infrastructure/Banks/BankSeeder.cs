using Finance.Modules.Cash.Application.Banks;
using Finance.Modules.Cash.Domain.Banks;
using Finance.Modules.Cash.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Cash.Infrastructure.Banks;

internal sealed class BankSeeder : IBankSeeder
{
    private readonly CashDbContext _dbContext;

    public BankSeeder(CashDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task EnsureSeededAsync(CancellationToken cancellationToken = default)
    {
        if (await _dbContext.Banks.AnyAsync(cancellationToken))
        {
            return;
        }

        foreach (DefaultBank bank in DefaultBanks.All)
        {
            var entity = new Bank(bank.Id, bank.Code, bank.Name, bank.IsActive)
            {
                LogoUrl = bank.LogoUrl,
                LogoKey = bank.LogoKey,
                BrandColor = bank.BrandColor,
                CountryCode = bank.CountryCode,
                DisplayName = bank.DisplayName
            };

            _dbContext.Banks.Add(entity);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
