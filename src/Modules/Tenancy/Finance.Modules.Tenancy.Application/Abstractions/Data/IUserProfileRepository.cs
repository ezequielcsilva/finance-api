using Finance.Modules.Tenancy.Domain.UserProfiles;

namespace Finance.Modules.Tenancy.Application.Abstractions.Data;

public interface IUserProfileRepository
{
    Task<UserProfile?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    Task AddAsync(UserProfile userProfile, CancellationToken cancellationToken = default);
}
