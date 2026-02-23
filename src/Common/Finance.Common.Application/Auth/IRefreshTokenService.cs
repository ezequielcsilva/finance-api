namespace Finance.Common.Application.Auth;

/// <summary>
/// Serviço de refresh de tokens.
/// </summary>
public interface IRefreshTokenService
{
    /// <summary>
    /// Renova access_token e refresh_token usando o refresh_token atual.
    /// </summary>
    Task<TokenExchangeResult> RefreshAsync(RefreshRequest request, CancellationToken cancellationToken = default);
}
