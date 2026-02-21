using System.Security.Claims;
using Finance.Common.Application.Exceptions;
using Finance.Common.Infrastructure.Authentication;
using Microsoft.AspNetCore.Http;

namespace Finance.Common.Infrastructure.Tenancy;

public interface ICurrentUser
{
    Guid UserId { get; }

    string? Email { get; }
}

internal sealed class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid UserId => _httpContextAccessor.HttpContext?.User.GetUserId() ??
                          throw new FinanceException("User.NotFound", "User identifier is unavailable");

    public string? Email => _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.Email)?.Value;
}
