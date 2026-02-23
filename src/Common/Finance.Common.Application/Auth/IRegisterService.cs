namespace Finance.Common.Application.Auth;

/// <summary>
/// Serviço de registro de usuário via Admin API do IdP.
/// Cria o usuário e retorna tokens (login automático).
/// </summary>
public interface IRegisterService
{
    /// <summary>
    /// Cria o usuário no IdP e retorna tokens de acesso.
    /// </summary>
    Task<TokenExchangeResult> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
}
