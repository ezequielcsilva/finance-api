using Finance.Common.Application.Auth;
using Finance.Common.Presentation.Endpoints;
using Finance.Modules.Tenants.Application.Abstractions.Data;
using Finance.Modules.Tenants.Application.UserProfiles;
using Finance.Modules.Tenants.Domain;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using System.Text;
using System.Text.Json;

namespace Finance.Api.Endpoints;

internal sealed class AuthRegister : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("auth/register", async (
            [FromBody] RegisterRequest? body,
            IRegisterService registerService,
            IUserProfileRepository userProfileRepository,
            IUnitOfWork unitOfWork,
            CancellationToken cancellationToken) =>
        {
            if (body is null || string.IsNullOrWhiteSpace(body.Email) || string.IsNullOrWhiteSpace(body.Password))
            {
                return Results.BadRequest(new { error = "invalid_request", error_description = "Corpo da requisição inválido." });
            }

            TokenExchangeResult result = await registerService.RegisterAsync(body, cancellationToken);

            if (TryExtractUserProfileData(result.Body, out Guid userId, out string? email))
            {
                UserProfile? existingProfile = await userProfileRepository.GetByUserIdAsync(userId, cancellationToken);
                if (existingProfile is null)
                {
                    await userProfileRepository.AddAsync(UserProfile.Create(userId, email), cancellationToken);
                    await unitOfWork.SaveChangesAsync(cancellationToken);
                }
            }

            return Results.Json(result.Body, statusCode: result.StatusCode);
        })
        .Accepts<RegisterRequest>("application/json")
        .WithName("AuthRegister")
        .WithSummary("Registro")
        .WithDescription("Cria novo usuário no IdP e retorna access_token e refresh_token (login automático).")
        .Produces<object>(StatusCodes.Status200OK, contentType: "application/json")
        .Produces<object>(StatusCodes.Status400BadRequest)
        .Produces<object>(StatusCodes.Status409Conflict)
        .AllowAnonymous()
        .WithTags("Auth");
    }

    private static bool TryExtractUserProfileData(object body, out Guid userId, out string? email)
    {
        userId = Guid.Empty;
        email = null;

        try
        {
            string bodyJson = JsonSerializer.Serialize(body);
            using var bodyDoc = JsonDocument.Parse(bodyJson);

            if (bodyDoc.RootElement.TryGetProperty("created_user_id", out JsonElement createdUserIdElement) &&
                Guid.TryParse(createdUserIdElement.GetString(), out Guid parsedCreatedUserId))
            {
                userId = parsedCreatedUserId;
                if (bodyDoc.RootElement.TryGetProperty("email", out JsonElement directEmailElement))
                {
                    email = directEmailElement.GetString();
                }
                return true;
            }

            if (!bodyDoc.RootElement.TryGetProperty("access_token", out JsonElement accessTokenElement))
            {
                return false;
            }

            string? jwt = accessTokenElement.GetString();
            if (string.IsNullOrWhiteSpace(jwt))
            {
                return false;
            }

            string[] parts = jwt.Split('.');
            if (parts.Length < 2)
            {
                return false;
            }

            string payload = parts[1]
                .Replace('-', '+')
                .Replace('_', '/');

            int pad = 4 - payload.Length % 4;
            if (pad is > 0 and < 4)
            {
                payload = payload.PadRight(payload.Length + pad, '=');
            }

            byte[] payloadBytes = Convert.FromBase64String(payload);
            using var payloadDoc = JsonDocument.Parse(Encoding.UTF8.GetString(payloadBytes));

            if (!payloadDoc.RootElement.TryGetProperty("sub", out JsonElement subElement) ||
                !Guid.TryParse(subElement.GetString(), out userId))
            {
                return false;
            }

            if (payloadDoc.RootElement.TryGetProperty("email", out JsonElement emailElement))
            {
                email = emailElement.GetString();
            }

            return true;
        }
        catch
        {
            return false;
        }
    }
}
