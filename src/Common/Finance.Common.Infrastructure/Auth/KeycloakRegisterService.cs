using System.Net;
using System.Text;
using System.Text.Json;
using Finance.Common.Application.Auth;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Finance.Common.Infrastructure.Auth;

internal sealed class KeycloakRegisterService : IRegisterService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;
    private readonly ILoginService _loginService;
    private readonly ILogger<KeycloakRegisterService> _logger;

    public KeycloakRegisterService(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        ILoginService loginService,
        ILogger<KeycloakRegisterService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
        _loginService = loginService;
        _logger = logger;
    }

    public async Task<TokenExchangeResult> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
        {
            return new TokenExchangeResult(StatusCodes.Status400BadRequest, new
            {
                error = "invalid_request",
                error_description = "O parâmetro 'email' é obrigatório."
            });
        }

        if (string.IsNullOrWhiteSpace(request.Password))
        {
            return new TokenExchangeResult(StatusCodes.Status400BadRequest, new
            {
                error = "invalid_request",
                error_description = "O parâmetro 'password' é obrigatório."
            });
        }

        string? adminUsername = _configuration["Keycloak:AdminUsername"];
        string? adminPassword = _configuration["Keycloak:AdminPassword"];
        string? adminClientId = _configuration["Keycloak:AdminClientId"];
        string? adminClientSecret = _configuration["Keycloak:AdminClientSecret"];

        string? accessToken = null;
        using HttpClient httpClient = _httpClientFactory.CreateClient();

        if (!string.IsNullOrWhiteSpace(adminUsername) && !string.IsNullOrWhiteSpace(adminPassword))
        {
            accessToken = await GetAdminTokenViaMasterRealmAsync(httpClient, adminUsername, adminPassword, cancellationToken).ConfigureAwait(false);
        }

        if (string.IsNullOrEmpty(accessToken) && !string.IsNullOrWhiteSpace(adminClientId) && !string.IsNullOrWhiteSpace(adminClientSecret))
        {
            accessToken = await GetAdminTokenViaClientCredentialsAsync(httpClient, adminClientId, adminClientSecret, cancellationToken).ConfigureAwait(false);
        }

        if (string.IsNullOrEmpty(accessToken))
        {
            return new TokenExchangeResult(StatusCodes.Status500InternalServerError, new
            {
                error = "configuration_error",
                error_description = "Configure Keycloak:AdminUsername e Keycloak:AdminPassword (master realm) ou Keycloak:AdminClientId e Keycloak:AdminClientSecret (service account em finance realm)."
            });
        }

        string adminUsersUrl = KeycloakAuthHelpers.GetAdminUsersUrl(_configuration);

        string username = request.Email.Trim();
        string? firstName = string.IsNullOrWhiteSpace(request.FirstName) ? null : request.FirstName.Trim();
        string? lastName = string.IsNullOrWhiteSpace(request.LastName) ? null : request.LastName.Trim();
        object userPayload = new
        {
            username,
            email = request.Email.Trim(),
            emailVerified = true,
            firstName,
            lastName,
            enabled = true,
            attributes = BuildAttributes(firstName, lastName),
            credentials = new[]
            {
                new
                {
                    type = "password",
                    value = request.Password,
                    temporary = false
                }
            }
        };

        using var requestMessage = new HttpRequestMessage(HttpMethod.Post, adminUsersUrl)
        {
            Content = new StringContent(JsonSerializer.Serialize(userPayload), Encoding.UTF8, "application/json")
        };
        requestMessage.Headers.Add("Authorization", $"Bearer {accessToken}");

        using HttpResponseMessage createUserResponse = await httpClient.SendAsync(requestMessage, cancellationToken).ConfigureAwait(false);

        if (createUserResponse.StatusCode == HttpStatusCode.Conflict)
        {
            return new TokenExchangeResult(StatusCodes.Status409Conflict, new
            {
                error = "user_exists",
                error_description = "Já existe um usuário com este e-mail ou nome de usuário."
            });
        }

        if (!createUserResponse.IsSuccessStatusCode)
        {
            string errorBody = await createUserResponse.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            object errorDetails = string.IsNullOrEmpty(errorBody)
                ? new { error = "registration_failed", error_description = "Keycloak retornou erro ao criar usuário." }
                : JsonSerializer.Deserialize<object>(errorBody) ?? new { error = "registration_failed", error_description = errorBody };

            return new TokenExchangeResult((int)createUserResponse.StatusCode, errorDetails);
        }

        string? createdUserId = TryExtractCreatedUserIdString(createUserResponse);
        if (string.IsNullOrEmpty(createdUserId))
        {
            _logger.LogWarning("Keycloak: usuário criado mas Location header vazio. Não foi possível atribuir role tenant-admin.");
        }
        else
        {
            await AssignTenantAdminRoleAsync(httpClient, accessToken, createdUserId, cancellationToken).ConfigureAwait(false);
        }

        Guid? createdUserIdGuid = Guid.TryParse(createdUserId, out Guid g) ? g : (Guid?)null;

        TokenExchangeResult loginResult = await _loginService.LoginAsync(
            new LoginRequest(username, request.Password),
            cancellationToken).ConfigureAwait(false);

        return EnrichResultWithCreatedUserId(loginResult, createdUserIdGuid);
    }

    private async Task<string?> GetAdminTokenViaMasterRealmAsync(
        HttpClient httpClient,
        string adminUsername,
        string adminPassword,
        CancellationToken cancellationToken)
    {
        string tokenUrl = KeycloakAuthHelpers.GetMasterTokenUrl(_configuration);
        var form = new Dictionary<string, string>
        {
            ["grant_type"] = "password",
            ["client_id"] = "admin-cli",
            ["username"] = adminUsername,
            ["password"] = adminPassword
        };

        using var content = new FormUrlEncodedContent(form);
        using HttpResponseMessage response = await httpClient.PostAsync(new Uri(tokenUrl), content, cancellationToken).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        string json = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        using var doc = JsonDocument.Parse(json);
        if (!doc.RootElement.TryGetProperty("access_token", out JsonElement tokenEl))
        {
            return null;
        }

        return tokenEl.GetString();
    }

    private async Task<string?> GetAdminTokenViaClientCredentialsAsync(
        HttpClient httpClient,
        string adminClientId,
        string adminClientSecret,
        CancellationToken cancellationToken)
    {
        string tokenUrl = KeycloakAuthHelpers.GetTokenUrl(_configuration);
        var form = new Dictionary<string, string>
        {
            ["grant_type"] = "client_credentials",
            ["client_id"] = adminClientId,
            ["client_secret"] = adminClientSecret
        };

        using var content = new FormUrlEncodedContent(form);
        using HttpResponseMessage response = await httpClient.PostAsync(new Uri(tokenUrl), content, cancellationToken).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        string json = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        using var doc = JsonDocument.Parse(json);
        if (!doc.RootElement.TryGetProperty("access_token", out JsonElement tokenEl))
        {
            return null;
        }

        return tokenEl.GetString();
    }

    private async Task AssignTenantAdminRoleAsync(
        HttpClient httpClient,
        string accessToken,
        string userId,
        CancellationToken cancellationToken)
    {
        const string TenantAdminRoleName = "tenant-admin";
        string roleUrl = KeycloakAuthHelpers.GetAdminRoleByNameUrl(_configuration, TenantAdminRoleName);

        using var roleRequest = new HttpRequestMessage(HttpMethod.Get, roleUrl);
        roleRequest.Headers.Add("Authorization", $"Bearer {accessToken}");

        using HttpResponseMessage roleResponse = await httpClient.SendAsync(roleRequest, cancellationToken).ConfigureAwait(false);
        if (!roleResponse.IsSuccessStatusCode)
        {
            string? errorBody = await roleResponse.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            _logger.LogWarning(
                "Keycloak: falha ao obter role {Role}. Status: {Status}. UserId: {UserId}. Detalhes: {Details}",
                TenantAdminRoleName,
                (int)roleResponse.StatusCode,
                userId,
                errorBody);
            return;
        }

        string roleJson = await roleResponse.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        using var roleDoc = JsonDocument.Parse(roleJson);
        JsonElement roleElement = roleDoc.RootElement;

        if (!roleElement.TryGetProperty("id", out JsonElement idEl) || string.IsNullOrEmpty(idEl.GetString()))
        {
            _logger.LogWarning("Keycloak: role {Role} não retornou id válido. UserId: {UserId}", TenantAdminRoleName, userId);
            return;
        }

        object rolePayload = new[]
        {
            new
            {
                id = idEl.GetString(),
                name = roleElement.TryGetProperty("name", out JsonElement nameEl) ? nameEl.GetString() : TenantAdminRoleName,
                composite = roleElement.TryGetProperty("composite", out JsonElement compEl) && compEl.GetBoolean(),
                clientRole = roleElement.TryGetProperty("clientRole", out JsonElement crEl) && crEl.GetBoolean(),
                containerId = roleElement.TryGetProperty("containerId", out JsonElement cidEl) ? cidEl.GetString() : null
            }
        };

        string roleMappingsUrl = KeycloakAuthHelpers.GetAdminUserRoleMappingsUrl(_configuration, userId);
        using var mapRequest = new HttpRequestMessage(HttpMethod.Post, roleMappingsUrl)
        {
            Content = new StringContent(JsonSerializer.Serialize(rolePayload), Encoding.UTF8, "application/json")
        };
        mapRequest.Headers.Add("Authorization", $"Bearer {accessToken}");

        using HttpResponseMessage mapResponse = await httpClient.SendAsync(mapRequest, cancellationToken).ConfigureAwait(false);
        if (mapResponse.IsSuccessStatusCode)
        {
            if (_logger.IsEnabled(LogLevel.Information))
            {
                _logger.LogInformation("Keycloak: role {Role} atribuída ao usuário {UserId}", TenantAdminRoleName, userId);
            }
        }
        else
        {
            string? errorBody = await mapResponse.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            _logger.LogWarning(
                "Keycloak: falha ao atribuir role {Role} ao usuário {UserId}. Status: {Status}. Detalhes: {Details}. " +
                "Verifique se o client AdminClientId tem a role manage-users em realm-management.",
                TenantAdminRoleName,
                userId,
                (int)mapResponse.StatusCode,
                errorBody);
        }
    }


    private static Dictionary<string, string[]> BuildAttributes(string? firstName, string? lastName)
    {
        Dictionary<string, string[]> attributes = new();

        if (!string.IsNullOrWhiteSpace(firstName))
        {
            attributes["given_name"] = [firstName];
        }

        if (!string.IsNullOrWhiteSpace(lastName))
        {
            attributes["family_name"] = [lastName];
        }

        return attributes;
    }

    private static string? TryExtractCreatedUserIdString(HttpResponseMessage createUserResponse)
    {
        string? path = createUserResponse.Headers.Location?.AbsolutePath;
        if (string.IsNullOrWhiteSpace(path))
        {
            return null;
        }

        return path.Split('/', StringSplitOptions.RemoveEmptyEntries).LastOrDefault();
    }

    private static TokenExchangeResult EnrichResultWithCreatedUserId(TokenExchangeResult loginResult, Guid? createdUserId)
    {
        if (createdUserId is null)
        {
            return loginResult;
        }

        Dictionary<string, object?> body = new()
        {
            ["created_user_id"] = createdUserId.Value
        };

        try
        {
            string originalJson = JsonSerializer.Serialize(loginResult.Body);
            using var originalDoc = JsonDocument.Parse(originalJson);

            if (originalDoc.RootElement.ValueKind == JsonValueKind.Object)
            {
                foreach (JsonProperty property in originalDoc.RootElement.EnumerateObject())
                {
                    body[property.Name] = property.Value.Deserialize<object>();
                }
            }
            else
            {
                body["result"] = originalDoc.RootElement.Deserialize<object>();
            }
        }
        catch
        {
            body["result"] = loginResult.Body;
        }

        return new TokenExchangeResult(loginResult.StatusCode, body);
    }
}
