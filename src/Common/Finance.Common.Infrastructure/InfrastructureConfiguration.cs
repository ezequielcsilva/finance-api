using Finance.Common.Application.Clock;
using Finance.Common.Application.Data;
using Finance.Common.Application.EventLog;
using Finance.Common.Application.Localization;
using Finance.Common.Infrastructure.Authentication;
using Finance.Common.Infrastructure.Data;
using Finance.Common.Infrastructure.Database;
using Finance.Common.Infrastructure.EventLog;
using Finance.Common.Infrastructure.Outbox;
using Finance.Common.Infrastructure.Tenancy;
using Finance.Common.Resources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Finance.Common.Application.Caching;
using Finance.Common.Application.EventBus;
using Finance.Common.Infrastructure.Caching;
using Finance.Common.Infrastructure.EventBus;
using MassTransit;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Npgsql;
using StackExchange.Redis;

namespace Finance.Common.Infrastructure;

public static class InfrastructureConfiguration
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        params Action<IMassTransitRegistrationConfigurator>[] configureConsumers)
    {
        services.AddAuthenticationInternal();

        string databaseConnectionString = configuration.GetConnectionString("Database")
            ?? throw new InvalidOperationException("Database connection string is required");

        NpgsqlDataSource npgsqlDataSource = new NpgsqlDataSourceBuilder(databaseConnectionString).Build();
        services.TryAddSingleton(npgsqlDataSource);
        services.TryAddSingleton<IDbConnectionFactory, DbConnectionFactory>();
        services.TryAddSingleton<IDateTimeProvider, Clock.DateTimeProvider>();
        services.TryAddSingleton<InsertOutboxMessagesInterceptor>();

        string? redisConnectionString = configuration.GetConnectionString("Cache");
        if (!string.IsNullOrEmpty(redisConnectionString))
        {
            try
            {
                IConnectionMultiplexer connectionMultiplexer = ConnectionMultiplexer.Connect(redisConnectionString);
                services.AddSingleton(connectionMultiplexer);
                services.AddStackExchangeRedisCache(options =>
                    options.ConnectionMultiplexerFactory = () => Task.FromResult(connectionMultiplexer));
            }
            catch
            {
                services.AddDistributedMemoryCache();
            }
        }
        else
        {
            services.AddDistributedMemoryCache();
        }

        services.TryAddSingleton<ICacheService, CacheService>();
        services.TryAddSingleton<IEventBus, EventBus>();

        string? rabbitMqConnectionString = configuration.GetConnectionString("RabbitMQ");
        services.AddMassTransit(configure =>
        {
            foreach (Action<IMassTransitRegistrationConfigurator> configureConsumersAction in configureConsumers)
            {
                configureConsumersAction(configure);
            }

            configure.SetKebabCaseEndpointNameFormatter();
            if (!string.IsNullOrEmpty(rabbitMqConnectionString))
            {
                configure.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host(new Uri(rabbitMqConnectionString), h =>
                    {
                        h.ConfigureBatchPublish(x => x.Enabled = true);
                    });
                    cfg.ConfigureEndpoints(context);
                });
            }
            else
            {
                configure.UsingInMemory((context, cfg) => cfg.ConfigureEndpoints(context));
            }
        });

        services.AddDbContext<EventLogDbContext>(options =>
        {
            options
                .UseNpgsql(
                    databaseConnectionString,
                    npgsqlOptions => npgsqlOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Common))
                .UseSnakeCaseNamingConvention();
        });

        services.TryAddScoped<IEventLogWriter, EfCoreEventLogWriter>();
        services.TryAddScoped<IEventLogQuery, EfCoreEventLogQuery>();

        services.TryAddScoped<ICurrentTenant, CurrentTenant>();
        services.TryAddScoped<ICurrentUser, CurrentUser>();
        services.TryAddScoped<ICategoryLocalization, CategoryLocalizationService>();

        services.AddTransient<IClaimsTransformation, KeycloakRoleClaimsTransformation>();

        return services;
    }
}
