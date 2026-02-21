using Finance.Common.Domain;

namespace Finance.Modules.Tenancy.Application.Tenants.CreateTenant;

public interface ICommand<TResponse>
{
}

public interface ICommand : ICommand<Result>
{
}
