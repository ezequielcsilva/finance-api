namespace Finance.Modules.Tenancy.Application.Me;

public interface IBootstrapService
{
    Task<BootstrapResult> BootstrapAsync(CancellationToken cancellationToken = default);
}
