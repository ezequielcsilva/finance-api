using System.Reflection;
using Finance.Common.Application.Features;
using Finance.Common.Application.Messaging;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Infrastructure.Outbox;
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
using Finance.Modules.Tenants.Infrastructure.Outbox;
using Finance.Modules.Tenants.Infrastructure.Subscriptions;
using Finance.Modules.Tenants.Application.CreateTenantForNewUser;
using Finance.Modules.Tenants.Infrastructure.CreateTenantForNewUser;
using Finance.Modules.Tenants.Infrastructure.Tenants;
using Finance.Modules.Tenants.Infrastructure.UserProfiles;
using Finance.Modules.Tenants.Infrastructure.Webhooks;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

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
        services.Configure<Outbox.OutboxOptions>(
            configuration.GetSection(Outbox.OutboxOptions.SectionName));
        services.AddDomainEventHandlers(Application.AssemblyReference.Assembly);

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
        services.AddScoped<IMembershipRepository, MembershipRepository>();
        services.AddScoped<IUserProfileRepository, UserProfileRepository>();
        services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
        services.AddScoped<IBootstrapService, BootstrapService>();
        services.AddScoped<ICreateTenantForNewUserService, CreateTenantForNewUserService>();
        services.AddScoped<IFeatureChecker, FeatureChecker>();
        services.AddScoped<IWebhookSubscriptionRepository, WebhookSubscriptionRepository>();
        services.AddScoped<IWebhookDeliveryRepository, WebhookDeliveryRepository>();
        services.AddScoped<IWebhookEnqueueService, WebhookEnqueueService>();
        services.AddScoped<IWebhookSignatureService, WebhookSignatureService>();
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
