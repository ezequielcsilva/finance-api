using Finance.Modules.Tenants.Domain;

namespace Finance.Modules.Tenants.Application.UserProfiles;

public interface IUserProfileRepository
{
    Task<UserProfile?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    Task AddAsync(UserProfile userProfile, CancellationToken cancellationToken = default);
}
