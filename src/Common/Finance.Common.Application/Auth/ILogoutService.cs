namespace Finance.Common.Application.Auth;

/// <summary>
/// Serviço de logout que revoga o refresh token no IdP.
/// </summary>
public interface ILogoutService
{
    /// <summary>
    /// Revoga o refresh token no IdP.
    /// </summary>
    Task<LogoutResult> LogoutAsync(LogoutRequest request, CancellationToken cancellationToken = default);
}
