using Finance.Common.Application.Localization;
using Finance.Common.Infrastructure.Authentication;
using Finance.Common.Infrastructure.Tenancy;
using Finance.Common.Resources;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Finance.Common.Infrastructure;

public static class InfrastructureConfiguration
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddAuthenticationInternal();

        services.TryAddScoped<ICurrentTenant, CurrentTenant>();
        services.TryAddScoped<ICurrentUser, CurrentUser>();
        services.TryAddScoped<ICategoryLocalization, CategoryLocalizationService>();

        services.AddTransient<IClaimsTransformation, KeycloakRoleClaimsTransformation>();

        return services;
    }
}
