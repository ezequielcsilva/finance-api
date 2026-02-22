namespace Finance.Modules.Tenants.Application.Me;

public interface IBootstrapService
{
    Task<BootstrapResult> BootstrapAsync(CancellationToken cancellationToken = default);
}
