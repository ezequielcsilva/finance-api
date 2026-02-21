using System.Security.Claims;
using Finance.Common.Application.Exceptions;
using Finance.Common.Infrastructure.Authentication;
using Microsoft.AspNetCore.Http;

namespace Finance.Common.Infrastructure.Tenancy;

public interface ICurrentTenant
{
    Guid? TenantId { get; }

    Guid GetRequiredTenantId();
}

internal sealed class CurrentTenant : ICurrentTenant
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentTenant(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid? TenantId => _httpContextAccessor.HttpContext?.User.GetTenantId();

    public Guid GetRequiredTenantId()
    {
        return TenantId ?? throw new FinanceException("Tenant.Required", "Tenant ID is required but not found in token");
    }
}
