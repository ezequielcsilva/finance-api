using Finance.Common.Application.Features;
using Finance.Common.Presentation.Endpoints;
using Finance.Modules.Tenants.Application.Abstractions.Data;
using Finance.Modules.Tenants.Application.Me;
using Finance.Modules.Tenants.Application.Memberships.CreateMembership;
using Finance.Modules.Tenants.Application.Subscriptions;
using Finance.Modules.Tenants.Application.Tenants.CreateTenant;
using Finance.Modules.Tenants.Application.UserProfiles;
using Finance.Modules.Tenants.Application.Webhooks;
using Finance.Modules.Tenants.Infrastructure.Database;
using Finance.Modules.Tenants.Infrastructure.Features;
using Finance.Modules.Tenants.Infrastructure.Me;
using Finance.Modules.Tenants.Infrastructure.Memberships;
using Finance.Modules.Tenants.Infrastructure.Subscriptions;
using Finance.Modules.Tenants.Infrastructure.Tenants;
using Finance.Modules.Tenants.Infrastructure.UserProfiles;
using Finance.Modules.Tenants.Infrastructure.Webhooks;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Modules.Tenants.Infrastructure;

public static class TenantsModule
{
    public static void ConfigureConsumers(IBusRegistrationConfigurator configure)
    {
        configure.AddConsumer<TransactionCreatedWebhookConsumer>();
        configure.AddConsumer<BillCreatedWebhookConsumer>();
        configure.AddConsumer<LedgerCreatedWebhookConsumer>();
        configure.AddConsumer<TenantCreatedWebhookConsumer>();
        configure.AddConsumer<PlannedTransactionScheduledWebhookConsumer>();
    }

    public static IServiceCollection AddTenantsModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddInfrastructure(configuration);

        services.AddEndpoints(Presentation.AssemblyReference.Assembly);

        return services;
    }

    private static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<TenancyDbContext>((sp, options) =>
            options
                .UseNpgsql(
                    configuration.GetConnectionString("Database"),
                    npgsqlOptions => npgsqlOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Database.Schemas.Tenancy))
                .UseSnakeCaseNamingConvention());

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<TenancyDbContext>());

        services.AddScoped<ITenantRepository, TenantRepository>();
        services.AddScoped<IMembershipRepository, MembershipRepository>();
        services.AddScoped<IUserProfileRepository, UserProfileRepository>();
        services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
        services.AddScoped<IBootstrapService, BootstrapService>();
        services.AddScoped<IFeatureChecker, FeatureChecker>();
        services.AddScoped<IWebhookSubscriptionRepository, WebhookSubscriptionRepository>();
        services.AddScoped<IWebhookDeliveryRepository, WebhookDeliveryRepository>();
        services.AddScoped<IWebhookEnqueueService, WebhookEnqueueService>();
        services.AddScoped<IWebhookSignatureService, WebhookSignatureService>();
        services.AddHttpClient();
        services.Configure<WebhookOptions>(configuration.GetSection(WebhookOptions.SectionName));
        services.ConfigureOptions<ConfigureProcessWebhookDeliveriesJob>();
    }
}
