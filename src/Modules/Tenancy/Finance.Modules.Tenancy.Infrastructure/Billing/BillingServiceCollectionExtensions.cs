using Finance.Modules.Tenancy.Application.Billing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Stripe;

namespace Finance.Modules.Tenancy.Infrastructure.Billing;

internal static class BillingServiceCollectionExtensions
{
    public static IServiceCollection AddBilling(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<StripeOptions>(configuration.GetSection(StripeOptions.SectionName));

        string? secretKey = configuration[$"{StripeOptions.SectionName}:SecretKey"];
        if (!string.IsNullOrWhiteSpace(secretKey))
        {
            StripeConfiguration.ApiKey = secretKey;
            services.AddScoped<IBillingCheckoutService, StripeBillingCheckoutService>();
            services.AddScoped<IBillingWebhookHandler, StripeWebhookHandler>();
        }
        else
        {
            services.AddScoped<IBillingCheckoutService, NullBillingCheckoutService>();
        }

        services.AddScoped<IBillingWebhookEventRepository, BillingWebhookEventRepository>();

        return services;
    }
}
