using System.Text.Json;
using Finance.Common.Application.Auth;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace Finance.Common.Infrastructure.Auth;

internal sealed class KeycloakLogoutService : ILogoutService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public KeycloakLogoutService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    public async Task<LogoutResult> LogoutAsync(LogoutRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            return new LogoutResult(StatusCodes.Status400BadRequest, new
            {
                error = "invalid_request",
                error_description = "O parâmetro 'refresh_token' é obrigatório."
            });
        }

        string logoutUrl = KeycloakAuthHelpers.GetLogoutUrl(_configuration);
        string clientId = _configuration["Keycloak:ClientId"] ?? "finance-web";

        var form = new Dictionary<string, string>
        {
            ["client_id"] = clientId,
            ["refresh_token"] = request.RefreshToken
        };

        using HttpClient httpClient = _httpClientFactory.CreateClient();
        using FormUrlEncodedContent content = new(form);
        using HttpResponseMessage response = await httpClient.PostAsync(new Uri(logoutUrl), content, cancellationToken).ConfigureAwait(false);

        if (response.IsSuccessStatusCode)
        {
            return new LogoutResult((int)response.StatusCode, new { success = true });
        }

        string responseJson = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        object body = string.IsNullOrEmpty(responseJson)
            ? new { error = "logout_failed", error_description = "Empty response from identity provider" }
            : JsonSerializer.Deserialize<object>(responseJson) ?? new { error = "logout_failed", error_description = responseJson };

        return new LogoutResult((int)response.StatusCode, body);
    }
}
