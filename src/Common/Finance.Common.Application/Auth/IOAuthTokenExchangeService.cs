namespace Finance.Common.Application.Auth;

public interface IOAuthTokenExchangeService
{
    /// <summary>
    /// Troca o código de autorização OAuth2 por tokens de acesso.
    /// </summary>
    /// <param name="request">Código, redirectUri e opcionalmente code_verifier (PKCE).</param>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    /// <returns>StatusCode e corpo da resposta do provedor (sucesso ou erro).</returns>
    Task<TokenExchangeResult> ExchangeAsync(
        ExchangeAuthCodeRequest request,
        CancellationToken cancellationToken = default);
}
