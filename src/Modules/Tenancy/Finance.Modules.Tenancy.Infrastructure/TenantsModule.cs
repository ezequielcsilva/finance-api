using System.Reflection;
using Finance.Common.Application.Features;
using Finance.Common.Application.Tenancy;
using Finance.Common.Application.Messaging;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Infrastructure.Outbox;
using Finance.Modules.Tenancy.Application.Abstractions.Data;
using Finance.Modules.Tenancy.Application.Abstractions.Webhooks;
using Finance.Modules.Tenancy.Application.Entitlements;
using Finance.Modules.Tenancy.Application.Me;
using Finance.Modules.Tenancy.Infrastructure.Database;
using Finance.Modules.Tenancy.Infrastructure.Entitlements;
using Finance.Modules.Tenancy.Infrastructure.Plans;
using Finance.Modules.Tenancy.Infrastructure.Features;
using Finance.Modules.Tenancy.Infrastructure.Me;
using Finance.Modules.Tenancy.Infrastructure.Memberships;
using Finance.Modules.Tenancy.Infrastructure.Outbox;
using Finance.Modules.Tenancy.Infrastructure.Subscriptions;
using Finance.Modules.Tenancy.Infrastructure.BusinessEntities;
using Finance.Modules.Tenancy.Application.CreateTenantForNewUser;
using Finance.Modules.Tenancy.Infrastructure.CreateTenantForNewUser;
using Finance.Modules.Tenancy.Infrastructure.Tenants;
using Finance.Modules.Tenancy.Infrastructure.UserProfiles;
using Finance.Modules.Tenancy.Infrastructure.Billing;
using Finance.Modules.Tenancy.Infrastructure.Webhooks;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace Finance.Modules.Tenancy.Infrastructure;

public static class TenancyModule
{
    public static void ConfigureConsumers(IBusRegistrationConfigurator configure)
    {
        configure.AddConsumer<TenantCreatedWebhookConsumer>();
        // Ledger/Cash webhook consumers added when Cash module exists
    }

    public static IServiceCollection AddTenancyModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddInfrastructure(configuration);

        services.AddEndpoints(Finance.Modules.Tenancy.Presentation.AssemblyReference.Assembly);

        return services;
    }

    private static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<Outbox.OutboxOptions>(
            configuration.GetSection(Outbox.OutboxOptions.SectionName));
        services.AddDomainEventHandlers(Finance.Modules.Tenancy.Application.AssemblyReference.Assembly);

        services.AddDbContext<TenancyDbContext>((sp, options) =>
            options
                .AddInterceptors(sp.GetRequiredService<InsertOutboxMessagesInterceptor>())
                .UseNpgsql(
                    configuration.GetConnectionString("Database"),
                    npgsqlOptions => npgsqlOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Database.Schemas.Tenancy))
                .UseSnakeCaseNamingConvention());

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<TenancyDbContext>());

        services.AddScoped<ITenantRepository, TenantRepository>();
        services.AddScoped<IBusinessEntityRepository, BusinessEntityRepository>();
        services.AddScoped<IBusinessEntityExistenceChecker, BusinessEntityExistenceChecker>();
        services.AddScoped<IMembershipRepository, MembershipRepository>();
        services.AddScoped<IUserProfileRepository, UserProfileRepository>();
        services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
        services.AddScoped<IPlanRepository, PlanRepository>();
        services.AddScoped<IEntitlementsProvider, EntitlementsProvider>();
        services.AddScoped<IBootstrapService, BootstrapService>();
        services.AddScoped<ICreateTenantForNewUserService, CreateTenantForNewUserService>();
        services.AddScoped<IFeatureChecker, FeatureChecker>();
        services.AddScoped<IWebhookSubscriptionRepository, WebhookSubscriptionRepository>();
        services.AddScoped<IWebhookDeliveryRepository, WebhookDeliveryRepository>();
        services.AddScoped<IWebhookEnqueueService, WebhookEnqueueService>();
        services.AddScoped<IWebhookSignatureService, WebhookSignatureService>();
        services.AddBilling(configuration);
        services.AddHttpClient();

        services.AddQuartz();
        services.ConfigureOptions<Outbox.ConfigureProcessTenancyOutboxJob>();
        services.Configure<WebhookOptions>(configuration.GetSection(WebhookOptions.SectionName));
        services.ConfigureOptions<ConfigureProcessWebhookDeliveriesJob>();
    }

    private static IServiceCollection AddDomainEventHandlers(
        this IServiceCollection services,
        Assembly assembly)
    {
        Type[] handlerTypes = assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && !t.IsGenericTypeDefinition &&
                        t.GetInterfaces().Any(i =>
                            i.IsGenericType &&
                            i.GetGenericTypeDefinition() == typeof(IDomainEventHandler<>)))
            .ToArray();

        foreach (Type handlerType in handlerTypes)
        {
            services.AddScoped(handlerType);

            Type domainEvent = handlerType
                .GetInterfaces()
                .First(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IDomainEventHandler<>))
                .GetGenericArguments()[0];

            Type closedIdempotentHandler = typeof(Outbox.IdempotentDomainEventHandler<>).MakeGenericType(domainEvent);
            services.Decorate(handlerType, closedIdempotentHandler);
        }

        return services;
    }
}
