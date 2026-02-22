using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

namespace Finance.Common.Infrastructure.Authentication;

internal sealed class KeycloakRoleClaimsTransformation : IClaimsTransformation
{
    /// <summary>
    /// Claim type used for role checks (matches JwtBearerOptions.RoleClaimType).
    /// </summary>
    public const string RoleClaimType = "roles";

    public Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        if (principal.Identity is not ClaimsIdentity identity)
        {
            return Task.FromResult(principal);
        }

        HashSet<string> collectedRoles = new();

        AddRealmRoles(identity, collectedRoles);
        AddClientRoles(identity, collectedRoles);

        if (collectedRoles.Count == 0)
        {
            return Task.FromResult(principal);
        }

        ClaimsIdentity claimsIdentity = new();
        foreach (string role in collectedRoles)
        {
            claimsIdentity.AddClaim(new Claim(RoleClaimType, role));
            claimsIdentity.AddClaim(new Claim(ClaimTypes.Role, role));
        }

        principal.AddIdentity(claimsIdentity);
        return Task.FromResult(principal);
    }

    private static void AddRealmRoles(ClaimsPrincipal principal, ClaimsIdentity identity, HashSet<string> collectedRoles)
    {
        Claim? realmAccessClaim = identity.FindFirst("realm_access");
        if (realmAccessClaim?.Value == null)
        {
            return;
        }

        try
        {
            using var doc = System.Text.Json.JsonDocument.Parse(realmAccessClaim.Value);
            if (doc.RootElement.TryGetProperty("roles", out var rolesElement))
            {
                foreach (var role in rolesElement.EnumerateArray())
                {
                    string? roleValue = role.GetString();
                    if (roleValue is { Length: > 0 })
                    {
                        collectedRoles.Add(roleValue);
                    }
                }
            }
        }
        catch
        {
            // Ignore JSON parsing errors
        }
    }

    private static void AddClientRoles(ClaimsIdentity identity, HashSet<string> collectedRoles)
    {
        Claim? resourceAccessClaim = identity.FindFirst("resource_access");
        if (resourceAccessClaim?.Value == null)
        {
            return;
        }

        try
        {
            using System.Text.Json.JsonDocument doc = System.Text.Json.JsonDocument.Parse(resourceAccessClaim.Value);
            foreach (System.Text.Json.JsonProperty clientProp in doc.RootElement.EnumerateObject())
            {
                if (clientProp.Value.TryGetProperty("roles", out System.Text.Json.JsonElement rolesElement))
                {
                    foreach (System.Text.Json.JsonElement role in rolesElement.EnumerateArray())
                    {
                        string? roleValue = role.GetString();
                        if (roleValue is { Length: > 0 })
                        {
                            collectedRoles.Add(roleValue);
                        }
                    }
                }
            }
        }
        catch
        {
            // Ignore JSON parsing errors
        }
    }
}
