using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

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

        // Quando o container não alcança keycloak.contaclara.app, usar URL interna para JWKS
        string? metadataAddress = configuration[$"{ConfigurationSectionName}:MetadataAddress"]?.Trim();
        string? jwksUriOverride = configuration[$"{ConfigurationSectionName}:JwksUriOverride"]?.Trim();
        if (!string.IsNullOrEmpty(metadataAddress) && !string.IsNullOrEmpty(jwksUriOverride))
        {
            options.MetadataAddress = metadataAddress;
            options.ConfigurationManager = new ConfigurationManager<OpenIdConnectConfiguration>(
                metadataAddress,
                new InternalJwksConfigurationRetriever(jwksUriOverride));
        }
    }

    public void Configure(string? name, JwtBearerOptions options)
    {
        Configure(options);
    }
}
