using Finance.Modules.Tenants.Application.UserProfiles;
using Finance.Modules.Tenants.Domain;
using Finance.Modules.Tenants.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Tenants.Infrastructure.UserProfiles;

internal sealed class UserProfileRepository : IUserProfileRepository
{
    private readonly TenancyDbContext _dbContext;

    public UserProfileRepository(TenancyDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<UserProfile?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.UserProfiles
            .FirstOrDefaultAsync(u => u.UserId == userId, cancellationToken).ConfigureAwait(false);
    }

    public async Task AddAsync(UserProfile userProfile, CancellationToken cancellationToken = default)
    {
        await _dbContext.UserProfiles.AddAsync(userProfile, cancellationToken).ConfigureAwait(false);
    }
}
