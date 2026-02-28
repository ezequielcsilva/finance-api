using System.Text.Json;
using Finance.Common.Application.Auth;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace Finance.Common.Infrastructure.Auth;

internal sealed class KeycloakForgotPasswordService : IForgotPasswordService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public KeycloakForgotPasswordService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    public async Task<ForgotPasswordResult> RequestAsync(ForgotPasswordRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
        {
            return new ForgotPasswordResult(StatusCodes.Status400BadRequest, new
            {
                error = "invalid_request",
                error_description = "O parâmetro 'email' é obrigatório."
            });
        }

        string? adminClientId = _configuration["Keycloak:AdminClientId"];
        string? adminClientSecret = _configuration["Keycloak:AdminClientSecret"];

        if (string.IsNullOrWhiteSpace(adminClientId) || string.IsNullOrWhiteSpace(adminClientSecret))
        {
            return new ForgotPasswordResult(StatusCodes.Status500InternalServerError, new
            {
                error = "configuration_error",
                error_description = "Keycloak Admin client não configurado (AdminClientId/AdminClientSecret)."
            });
        }

        string tokenUrl = KeycloakAuthHelpers.GetTokenUrl(_configuration);
        string adminUsersUrl = KeycloakAuthHelpers.GetAdminUsersUrl(_configuration);

        using HttpClient httpClient = _httpClientFactory.CreateClient();

        var clientCredentialsForm = new Dictionary<string, string>
        {
            ["grant_type"] = "client_credentials",
            ["client_id"] = adminClientId,
            ["client_secret"] = adminClientSecret
        };

        using FormUrlEncodedContent credentialsContent = new(clientCredentialsForm);
        using HttpResponseMessage tokenResponse = await httpClient.PostAsync(new Uri(tokenUrl), credentialsContent, cancellationToken).ConfigureAwait(false);

        if (!tokenResponse.IsSuccessStatusCode)
        {
            return new ForgotPasswordResult(StatusCodes.Status500InternalServerError, new
            {
                error = "admin_token_failed",
                error_description = "Não foi possível obter token de administração do Keycloak."
            });
        }

        string tokenResponseJson = await tokenResponse.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        using var tokenDoc = JsonDocument.Parse(tokenResponseJson);
        string? accessToken = tokenDoc.RootElement.GetProperty("access_token").GetString();

        if (string.IsNullOrEmpty(accessToken))
        {
            return new ForgotPasswordResult(StatusCodes.Status500InternalServerError, new
            {
                error = "admin_token_failed",
                error_description = "Resposta do Keycloak não contém access_token."
            });
        }

        string email = request.Email.Trim();
        string searchUrl = $"{adminUsersUrl}?email={Uri.EscapeDataString(email)}&exact=true";

        using var searchRequest = new HttpRequestMessage(HttpMethod.Get, searchUrl);
        searchRequest.Headers.Add("Authorization", $"Bearer {accessToken}");

        using HttpResponseMessage usersResponse = await httpClient.SendAsync(searchRequest, cancellationToken).ConfigureAwait(false);

        if (!usersResponse.IsSuccessStatusCode)
        {
            return new ForgotPasswordResult(StatusCodes.Status500InternalServerError, new
            {
                error = "search_failed",
                error_description = "Não foi possível buscar usuário."
            });
        }

        string usersJson = await usersResponse.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        using var usersDoc = JsonDocument.Parse(usersJson);
        JsonElement usersArray = usersDoc.RootElement;

        if (usersArray.GetArrayLength() == 0)
        {
            return OkResult();
        }

        string? userId = usersArray[0].GetProperty("id").GetString();
        if (string.IsNullOrEmpty(userId))
        {
            return OkResult();
        }

        string executeActionsUrl = KeycloakAuthHelpers.GetAdminExecuteActionsEmailUrl(_configuration, userId);
        using var executeRequest = new HttpRequestMessage(HttpMethod.Put, executeActionsUrl)
        {
            Content = new StringContent("[\"UPDATE_PASSWORD\"]", System.Text.Encoding.UTF8, "application/json")
        };
        executeRequest.Headers.Add("Authorization", $"Bearer {accessToken}");

        using HttpResponseMessage executeResponse = await httpClient.SendAsync(executeRequest, cancellationToken).ConfigureAwait(false);

        return OkResult();
    }

    private static ForgotPasswordResult OkResult()
    {
        return new ForgotPasswordResult(StatusCodes.Status200OK, new
        {
            success = true,
            message = "Se o email estiver cadastrado, você receberá um link para redefinir a senha."
        });
    }
}
