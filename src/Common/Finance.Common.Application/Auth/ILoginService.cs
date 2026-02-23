namespace Finance.Common.Application.Auth;

/// <summary>
/// Serviço de login via Resource Owner Password Credentials (ROPC).
/// </summary>
public interface ILoginService
{
    /// <summary>
    /// Autentica o usuário com username e password, retornando tokens do IdP.
    /// </summary>
    Task<TokenExchangeResult> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
}
