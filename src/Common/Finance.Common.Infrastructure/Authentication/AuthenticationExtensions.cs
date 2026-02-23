using Finance.Common.Application.Authorization;
using Finance.Common.Infrastructure.Authorization;
using Finance.Common.Presentation.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Common.Infrastructure.Authentication;

internal static class AuthenticationExtensions
{
    internal static IServiceCollection AddAuthenticationInternal(this IServiceCollection services)
    {
        services.AddSingleton<IPermissionChecker, PermissionChecker>();
        services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();

        services.AddAuthorization(options =>
        {
            options.AddPolicy(AuthorizationPolicies.PlatformAdmin,
                policy => policy.RequireRole(AuthorizationPolicies.RolePlatformAdmin));

            options.AddPolicy(AuthorizationPolicies.TenantAdmin,
                policy => policy.RequireRole(
                    AuthorizationPolicies.RoleTenantAdmin,
                    AuthorizationPolicies.RolePlatformAdmin));

            options.AddPolicy(AuthorizationPolicies.TenantUser,
                policy => policy.RequireRole(
                    AuthorizationPolicies.RoleTenantUser,
                    AuthorizationPolicies.RoleTenantAdmin,
                    AuthorizationPolicies.RolePlatformAdmin));

            AddPermissionPolicy(options, Permissions.MembershipsManage);
            AddPermissionPolicy(options, Permissions.PeriodsClose);
            AddPermissionPolicy(options, Permissions.PeriodsReopen);
            AddPermissionPolicy(options, Permissions.LgpdAnonymize);
        });

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer();

        services.AddHttpContextAccessor();

        services.ConfigureOptions<JwtBearerConfigureOptions>();

        return services;
    }

    private static void AddPermissionPolicy(AuthorizationOptions options, string permission)
    {
        options.AddPolicy(permission, policy =>
            policy.Requirements.Add(new PermissionRequirement(permission)));
    }
}
