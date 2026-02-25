using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace Finance.Common.Infrastructure.Authentication;

internal sealed class JwtBearerConfigureOptions(IConfiguration configuration)
    : IConfigureNamedOptions<JwtBearerOptions>
{
    private const string ConfigurationSectionName = "Authentication";

    public void Configure(JwtBearerOptions options)
    {
        configuration.GetSection(ConfigurationSectionName).Bind(options);
        options.TokenValidationParameters.RoleClaimType = KeycloakRoleClaimsTransformation.RoleClaimType;

        // ValidIssuer do metadata pode sobrescrever ValidIssuers; forçar uso apenas de ValidIssuers
        string[]? issuers = configuration.GetSection($"{ConfigurationSectionName}:TokenValidationParameters:ValidIssuers").Get<string[]>();
        if (issuers is { Length: > 0 })
        {
            options.TokenValidationParameters.ValidIssuer = null;
            options.TokenValidationParameters.ValidIssuers = issuers;
        }
    }

    public void Configure(string? name, JwtBearerOptions options)
    {
        Configure(options);
    }
}
