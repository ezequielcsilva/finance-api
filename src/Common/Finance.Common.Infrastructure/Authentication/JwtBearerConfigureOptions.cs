using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace Finance.Common.Infrastructure.Authentication;

internal sealed class JwtBearerConfigureOptions(IConfiguration configuration)
    : IConfigureNamedOptions<JwtBearerOptions>, IPostConfigureOptions<JwtBearerOptions>
{
    private const string ConfigurationSectionName = "Authentication";

    public void Configure(JwtBearerOptions options)
    {
        configuration.GetSection(ConfigurationSectionName).Bind(options);
        options.TokenValidationParameters.RoleClaimType = KeycloakRoleClaimsTransformation.RoleClaimType;

        string[]? issuers = configuration.GetSection($"{ConfigurationSectionName}:TokenValidationParameters:ValidIssuers").Get<string[]>();
        if (issuers is { Length: > 0 })
        {
            options.TokenValidationParameters.ValidIssuer = null;
            options.TokenValidationParameters.ValidIssuers = issuers;
        }
    }

    public void Configure(string? name, JwtBearerOptions options) => Configure(options);

    public void PostConfigure(string? name, JwtBearerOptions options)
    {
        // Roda APÓS JwtBearerPostConfigureOptions; substitui ConfigurationManager para usar JwksUriOverride
        string? metadataAddress = configuration[$"{ConfigurationSectionName}:MetadataAddress"]?.Trim();
        string? jwksUriOverride = configuration[$"{ConfigurationSectionName}:JwksUriOverride"]?.Trim();
        if (!string.IsNullOrEmpty(metadataAddress) && !string.IsNullOrEmpty(jwksUriOverride))
        {
            options.MetadataAddress = metadataAddress;
            var documentRetriever = new HttpDocumentRetriever { RequireHttps = false };
            options.ConfigurationManager = new ConfigurationManager<OpenIdConnectConfiguration>(
                metadataAddress,
                new InternalJwksConfigurationRetriever(jwksUriOverride),
                documentRetriever);
        }
    }
}
