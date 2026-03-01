namespace Finance.Modules.Tenancy.Application.CreateTenantForNewUser;

public interface ICreateTenantForNewUserService
{
    Task CreateAsync(Guid userId, string email, CancellationToken cancellationToken = default);
}
