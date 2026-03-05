using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;

namespace Finance.Common.Infrastructure.Authentication;

/// <summary>
/// OIDC configuration retriever that fetches JWKS from an internal URL (JwksUriOverride)
/// instead of the jwks_uri in the discovery document. Used when the API container cannot
/// reach the public Keycloak URL (e.g. keycloak.contaclara.app) but can reach the internal
/// infra (e.g. 192.168.1.32:8081).
/// </summary>
internal sealed class InternalJwksConfigurationRetriever(string jwksUriOverride)
    : IConfigurationRetriever<OpenIdConnectConfiguration>
{
    public async Task<OpenIdConnectConfiguration> GetConfigurationAsync(
        string address,
        IDocumentRetriever retriever,
        CancellationToken cancel)
    {
        string metadataJson = await retriever.GetDocumentAsync(address, cancel);
        var config = new OpenIdConnectConfiguration(metadataJson);

        string jwksJson = await retriever.GetDocumentAsync(jwksUriOverride, cancel);
        var jwks = new JsonWebKeySet(jwksJson);
        config.JsonWebKeySet = jwks;

        // Importante: o JwtBearer usa OpenIdConnectConfiguration.SigningKeys para resolver o "kid".
        // Apenas setar JsonWebKeySet não garante que SigningKeys seja populado em todas as versões.
        config.SigningKeys.Clear();
        foreach (SecurityKey key in jwks.GetSigningKeys())
        {
            config.SigningKeys.Add(key);
        }

        if (config.SigningKeys.Count == 0)
        {
            throw new InvalidOperationException(
                $"JWKS em {jwksUriOverride} não retornou chaves de assinatura. Verifique se o endpoint está acessível.");
        }

        return config;
    }
}
