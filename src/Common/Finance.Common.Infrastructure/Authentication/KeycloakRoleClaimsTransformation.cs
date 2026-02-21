using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

namespace Finance.Common.Infrastructure.Authentication;

internal sealed class KeycloakRoleClaimsTransformation : IClaimsTransformation
{
    public Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        if (principal.Identity is not ClaimsIdentity identity)
        {
            return Task.FromResult(principal);
        }

        var claimsIdentity = new ClaimsIdentity();

        var realmAccessClaim = identity.FindFirst("realm_access");
        if (realmAccessClaim?.Value != null)
        {
            try
            {
                var realmAccess = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(realmAccessClaim.Value);
                if (realmAccess?.TryGetValue("roles", out var roles) == true && roles is System.Text.Json.JsonElement rolesElement)
                {
                    foreach (var role in rolesElement.EnumerateArray())
                    {
                        var roleValue = role.GetString();
                        if (!string.IsNullOrEmpty(roleValue) && !identity.IsInRole(roleValue))
                        {
                            claimsIdentity.AddClaim(new Claim(ClaimTypes.Role, roleValue));
                        }
                    }
                }
            }
            catch
            {
                // Ignore JSON parsing errors
            }
        }

        if (claimsIdentity.Claims.Any())
        {
            principal.AddIdentity(claimsIdentity);
        }

        return Task.FromResult(principal);
    }
}
