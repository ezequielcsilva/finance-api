using System.Security.Claims;
using Finance.Common.Infrastructure.Authentication;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Api.Endpoints;

internal sealed class DebugToken : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("debug/token", (
            HttpContext context,
            IWebHostEnvironment environment) =>
        {
            if (environment.EnvironmentName is not "Development" and not "IntegrationTest")
            {
                return Results.NotFound();
            }

            if (context.User.Identity?.IsAuthenticated != true)
            {
                return Results.Json(new
                {
                    error = "Not authenticated",
                    detail = "Bearer token required. Use the token from Keycloak (see README)."
                }, statusCode: StatusCodes.Status401Unauthorized);
            }

            ClaimsPrincipal user = context.User;
            var roles = user.Claims
                .Where(c => c.Type == ClaimTypes.Role || c.Type == "role" || c.Type == "roles")
                .Select(c => c.Value)
                .Distinct()
                .OrderBy(r => r)
                .ToList();

            var rawClaims = new Dictionary<string, object?>();

            if (user.FindFirst("realm_access") is Claim realmAccess)
            {
                rawClaims["realm_access"] = realmAccess.Value;
            }

            if (user.FindFirst("resource_access") is Claim resourceAccess)
            {
                rawClaims["resource_access"] = resourceAccess.Value;
            }

            var response = new
            {
                user.Identity!.Name,
                iss = user.FindFirst("iss")?.Value,
                aud = user.FindAll("aud").Select(c => c.Value).ToList(),
                azp = user.FindFirst("azp")?.Value,
                sub = user.FindFirst(CustomClaims.Sub)?.Value ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                roles,
                rawClaims
            };

            return Results.Ok(response);
        })
        .WithName("DebugToken")
        .WithSummary("Debug token claims ( Development only )")
        .WithDescription("Returns the decoded JWT claims for diagnostic purposes. Available only in Development and IntegrationTest.")
        .Produces<object>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithMetadata(new AllowWithoutTenantAttribute { AllowWithoutTenant = true })
        .WithTags("Debug");
    }
}
