namespace Finance.Modules.Tenants.Application.CreateTenantForNewUser;

public interface ICreateTenantForNewUserService
{
    Task CreateAsync(Guid userId, string email, CancellationToken cancellationToken = default);
}
