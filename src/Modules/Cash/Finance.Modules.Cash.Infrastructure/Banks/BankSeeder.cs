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

        foreach (ParticipantesStrBankEntry entry in ParticipantesStrBanks.All)
        {
            Bank entity = new(entry.Id, entry.Code, entry.Name, isActive: true)
            {
                CountryCode = "BR",
                DisplayName = entry.Name
            };
            _dbContext.Banks.Add(entity);
        }

        Bank generic = new(
            DefaultBanks.GenericId,
            DefaultBanks.GenericCode,
            "Genérico",
            isActive: true)
        {
            BrandColor = "#999999",
            CountryCode = "BR",
            DisplayName = "Outros"
        };
        _dbContext.Banks.Add(generic);

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
