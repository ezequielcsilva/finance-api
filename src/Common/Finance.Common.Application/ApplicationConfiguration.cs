using Microsoft.Extensions.DependencyInjection;

namespace Finance.Common.Application;

public static class ApplicationConfiguration
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        return services;
    }
}
