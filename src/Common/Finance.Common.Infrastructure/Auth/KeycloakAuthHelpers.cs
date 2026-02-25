using Microsoft.Extensions.Configuration;

namespace Finance.Common.Infrastructure.Auth;

internal static class KeycloakAuthHelpers
{
    /// <summary>
    /// Resolve a base URL do Keycloak. Ordem de precedência (keys de deploy/env primeiro para não ser
    /// sobrescrito pelo localhost do appsettings.Development.json embutido na imagem):
    /// 1. Keycloak:BaseUrl, KeycloakAdmin:BaseUrl, Identity:BaseUrl, Authentication:Admin:BaseUrl
    /// 2. Keycloak:Authority
    /// 3. Extração de Authentication:MetadataAddress
    /// 4. localhost:18080 (apenas dev local)
    /// </summary>
    public static string ResolveAuthority(IConfiguration configuration)
    {
        string? authority =
            configuration["Keycloak:BaseUrl"]
            ?? configuration["KeycloakAdmin:BaseUrl"]
            ?? configuration["Identity:BaseUrl"]
            ?? configuration["Authentication:Admin:BaseUrl"]
            ?? configuration["Keycloak:Authority"];
        if (!string.IsNullOrEmpty(authority))
        {
            return authority.TrimEnd('/');
        }

        if (configuration["Authentication:MetadataAddress"] is string metadataAddress)
        {
            int idx = metadataAddress.IndexOf("/realms/", StringComparison.OrdinalIgnoreCase);
            if (idx >= 0)
            {
                return metadataAddress[..idx].TrimEnd('/');
            }
        }

        return "http://localhost:18080";
    }

    public static string GetTokenUrl(IConfiguration configuration)
    {
        string authority = ResolveAuthority(configuration);
        string realm = configuration["Keycloak:Realm"] ?? "finance";
        return $"{authority}/realms/{realm}/protocol/openid-connect/token";
    }

    /// <summary>
    /// Token URL do realm master para obter token de admin (admin-cli + password grant).
    /// Usado quando Keycloak:AdminUsername e Keycloak:AdminPassword estão configurados.
    /// </summary>
    public static string GetMasterTokenUrl(IConfiguration configuration) =>
        $"{ResolveAuthority(configuration)}/realms/master/protocol/openid-connect/token";

    public static string GetLogoutUrl(IConfiguration configuration)
    {
        string authority = ResolveAuthority(configuration);
        string realm = configuration["Keycloak:Realm"] ?? "finance";
        return $"{authority}/realms/{realm}/protocol/openid-connect/logout";
    }

    public static string GetAdminUsersUrl(IConfiguration configuration)
    {
        string authority = ResolveAuthority(configuration);
        string realm = configuration["Keycloak:Realm"] ?? "finance";
        return $"{authority}/admin/realms/{realm}/users";
    }

    public static string GetAdminExecuteActionsEmailUrl(IConfiguration configuration, string userId)
    {
        string authority = ResolveAuthority(configuration);
        string realm = configuration["Keycloak:Realm"] ?? "finance";
        return $"{authority}/admin/realms/{realm}/users/{userId}/execute-actions-email";
    }

    public static string GetAdminRoleByNameUrl(IConfiguration configuration, string roleName)
    {
        string authority = ResolveAuthority(configuration);
        string realm = configuration["Keycloak:Realm"] ?? "finance";
        return $"{authority}/admin/realms/{realm}/roles/{roleName}";
    }

    public static string GetAdminUserRoleMappingsUrl(IConfiguration configuration, string userId)
    {
        string authority = ResolveAuthority(configuration);
        string realm = configuration["Keycloak:Realm"] ?? "finance";
        return $"{authority}/admin/realms/{realm}/users/{userId}/role-mappings/realm";
    }
}
