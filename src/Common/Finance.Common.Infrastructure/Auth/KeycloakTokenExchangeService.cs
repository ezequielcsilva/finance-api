using System.Text.Json;
using Finance.Common.Application.Auth;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace Finance.Common.Infrastructure.Auth;

internal sealed class KeycloakTokenExchangeService : IOAuthTokenExchangeService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public KeycloakTokenExchangeService(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    public async Task<TokenExchangeResult> ExchangeAsync(
        ExchangeAuthCodeRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Code))
        {
            return new TokenExchangeResult(StatusCodes.Status400BadRequest, new
            {
                error = "invalid_request",
                error_description = "O parâmetro 'code' é obrigatório."
            });
        }

        if (string.IsNullOrWhiteSpace(request.RedirectUri))
        {
            return new TokenExchangeResult(StatusCodes.Status400BadRequest, new
            {
                error = "invalid_request",
                error_description = "redirectUri é obrigatório (deve ser a URL do frontend que recebeu o code do Keycloak)."
            });
        }

        string authority = ResolveAuthority();
        string realm = _configuration["Keycloak:Realm"] ?? "finance";
        string clientId = _configuration["Keycloak:ClientId"] ?? "finance-web";
        string tokenUrl = $"{authority}/realms/{realm}/protocol/openid-connect/token";

        var form = new Dictionary<string, string>
        {
            ["grant_type"] = "authorization_code",
            ["client_id"] = clientId,
            ["code"] = request.Code,
            ["redirect_uri"] = request.RedirectUri
        };
        if (!string.IsNullOrWhiteSpace(request.CodeVerifier))
        {
            form["code_verifier"] = request.CodeVerifier;
        }

        using HttpClient httpClient = _httpClientFactory.CreateClient();
        using FormUrlEncodedContent content = new(form);
        using HttpResponseMessage response = await httpClient.PostAsync(tokenUrl, content, cancellationToken);

        string responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
        object body = string.IsNullOrEmpty(responseJson)
            ? new { error = "token_exchange_failed", error_description = "Empty response from identity provider" }
            : JsonSerializer.Deserialize<object>(responseJson) ?? new { error = "token_exchange_failed", error_description = responseJson };

        return new TokenExchangeResult((int)response.StatusCode, body);
    }

    private string ResolveAuthority()
    {
        string? authority = _configuration["Keycloak:Authority"];
        if (!string.IsNullOrEmpty(authority))
        {
            return authority.TrimEnd('/');
        }

        if (_configuration["Authentication:MetadataAddress"] is string metadataAddress)
        {
            int idx = metadataAddress.IndexOf("/realms/", StringComparison.OrdinalIgnoreCase);
            if (idx >= 0)
            {
                return metadataAddress[..idx].TrimEnd('/');
            }
        }

        return "http://localhost:18080";
    }
}
