using System.Text.Json;
using Finance.Common.Application.Auth;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace Finance.Common.Infrastructure.Auth;

internal sealed class KeycloakRefreshTokenService : IRefreshTokenService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public KeycloakRefreshTokenService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    public async Task<TokenExchangeResult> RefreshAsync(RefreshRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            return new TokenExchangeResult(StatusCodes.Status400BadRequest, new
            {
                error = "invalid_request",
                error_description = "O parâmetro 'refresh_token' é obrigatório."
            });
        }

        string tokenUrl = KeycloakAuthHelpers.GetTokenUrl(_configuration);
        string clientId = _configuration["Keycloak:ClientId"] ?? "finance-web";

        var form = new Dictionary<string, string>
        {
            ["grant_type"] = "refresh_token",
            ["client_id"] = clientId,
            ["refresh_token"] = request.RefreshToken
        };

        using HttpClient httpClient = _httpClientFactory.CreateClient();
        using FormUrlEncodedContent content = new(form);
        using HttpResponseMessage response = await httpClient.PostAsync(new Uri(tokenUrl), content, cancellationToken).ConfigureAwait(false);

        string responseJson = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        object body = string.IsNullOrEmpty(responseJson)
            ? new { error = "refresh_failed", error_description = "Empty response from identity provider" }
            : JsonSerializer.Deserialize<object>(responseJson) ?? new { error = "refresh_failed", error_description = responseJson };

        return new TokenExchangeResult((int)response.StatusCode, body);
    }
}
