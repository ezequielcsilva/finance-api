using Finance.Modules.Tenancy.Application.Abstractions.Data;
using Finance.Modules.Tenancy.Domain.UserProfiles;
using Finance.Modules.Tenancy.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Tenancy.Infrastructure.UserProfiles;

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
            .FirstOrDefaultAsync(u => u.UserId == userId, cancellationToken);
    }

    public async Task<IReadOnlyDictionary<Guid, UserProfile>> GetByUserIdsAsync(IReadOnlyList<Guid> userIds, CancellationToken cancellationToken = default)
    {
        if (userIds.Count == 0)
        {
            return new Dictionary<Guid, UserProfile>();
        }

        var profiles = await _dbContext.UserProfiles
            .Where(u => userIds.Contains(u.UserId))
            .ToListAsync(cancellationToken);

        return profiles.ToDictionary(p => p.UserId);
    }

    public async Task<UserProfile?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var normalized = email?.Trim();
        if (string.IsNullOrEmpty(normalized))
        {
            return null;
        }

        return await _dbContext.UserProfiles
            .FirstOrDefaultAsync(
                u => u.Email != null && EF.Functions.ILike(u.Email, normalized),
                cancellationToken);
    }

    public async Task AddAsync(UserProfile userProfile, CancellationToken cancellationToken = default)
    {
        await _dbContext.UserProfiles.AddAsync(userProfile, cancellationToken);
    }
}
