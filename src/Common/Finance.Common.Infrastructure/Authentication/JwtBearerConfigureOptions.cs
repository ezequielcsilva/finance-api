using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace Finance.Common.Infrastructure.Authentication;

internal sealed class JwtBearerConfigureOptions(IConfiguration configuration, ILogger<JwtBearerConfigureOptions> logger)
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

        // Audience: suporta Authentication:Audience (env: Authentication__Audience) além de TokenValidationParameters:ValidAudience
        string? audience = configuration[$"{ConfigurationSectionName}:Audience"]?.Trim();
        if (!string.IsNullOrEmpty(audience) && string.IsNullOrEmpty(options.TokenValidationParameters.ValidAudience))
        {
            options.TokenValidationParameters.ValidAudience = audience;
        }

        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = ctx =>
            {
                logger.LogWarning(ctx.Exception, "JWT auth failed: {Message}", ctx.Exception.Message);
                return Task.CompletedTask;
            }
        };
    }

    public void Configure(string? name, JwtBearerOptions options) => Configure(options);

    public void PostConfigure(string? name, JwtBearerOptions options)
    {
        // JwtBearerPostConfigureOptions cria ConfigurationManager usando RequireHttpsMetadata no document retriever.
        // Com MetadataAddress interna (http://192.168.1.32:8081) e RequireHttpsMetadata=false, o fluxo default
        // já busca metadata e JWKS (jwks_uri do discovery) da origem interna.
        // JwksUriOverride: força JWKS de URL específica quando metadata e certs estão em origens diferentes.
        string? metadataAddress = configuration[$"{ConfigurationSectionName}:MetadataAddress"]?.Trim();
        string? jwksUriOverride = configuration[$"{ConfigurationSectionName}:JwksUriOverride"]?.Trim();
        if (string.IsNullOrEmpty(metadataAddress))
        {
            return;
        }
        options.MetadataAddress = metadataAddress;
        if (!string.IsNullOrEmpty(jwksUriOverride))
        {
            // Override: busca JWKS de jwksUriOverride (ex: LB interno diferente do metadata)
            HttpDocumentRetriever documentRetriever = new() { RequireHttps = false };
            options.ConfigurationManager = new ConfigurationManager<OpenIdConnectConfiguration>(
                metadataAddress,
                new InternalJwksConfigurationRetriever(jwksUriOverride),
                documentRetriever);
        }
    }
}
