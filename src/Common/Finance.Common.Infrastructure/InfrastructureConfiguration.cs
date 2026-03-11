using Finance.Common.Application.Caching;
using Finance.Common.Application.Idempotency;
using Finance.Common.Application.Clock;
using Finance.Common.Application.Data;
using Finance.Common.Application.EventBus;
using Finance.Common.Application.EventLog;
using Finance.Common.Application.Localization;
using Finance.Common.Application.Auth;
using Finance.Common.Infrastructure.Authentication;
using Finance.Common.Infrastructure.Auth;
using Finance.Common.Infrastructure.Caching;
using Finance.Common.Infrastructure.Idempotency;
using Finance.Common.Infrastructure.Data;
using Finance.Common.Infrastructure.Database;
using Finance.Common.Infrastructure.EventBus;
using Finance.Common.Infrastructure.EventLog;
using Finance.Common.Infrastructure.Outbox;
using Finance.Common.Infrastructure.Serialization;
using Finance.Common.Application.Tenancy;
using Finance.Common.Infrastructure.Tenancy;
using Finance.Common.Resources;
using MassTransit;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Npgsql;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using StackExchange.Redis;

namespace Finance.Common.Infrastructure;

public static class InfrastructureConfiguration
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        params Action<IBusRegistrationConfigurator>[] configureConsumers)
    {
        services.AddAuthenticationInternal();
        services.AddHttpClient();
        services.TryAddScoped<ILoginService, KeycloakLoginService>();
        services.TryAddScoped<IRegisterService, KeycloakRegisterService>();
        services.TryAddScoped<IRefreshTokenService, KeycloakRefreshTokenService>();
        services.TryAddScoped<ILogoutService, KeycloakLogoutService>();
        services.TryAddScoped<IForgotPasswordService, KeycloakForgotPasswordService>();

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
        services.TryAddSingleton<IIdempotencyService, IdempotencyService>();
        services.TryAddSingleton<IEventBus, Finance.Common.Infrastructure.EventBus.EventBus>();

        string? rabbitMqConnectionString = configuration.GetConnectionString("RabbitMQ");
        services.AddMassTransit(configure =>
        {
            foreach (Action<IBusRegistrationConfigurator> configureConsumersAction in configureConsumers)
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
                    cfg.ConfigureNewtonsoftJsonSerializer(settings =>
                    {
                        settings.TypeNameHandling = SerializerSettings.Instance.TypeNameHandling;
                        settings.MetadataPropertyHandling = SerializerSettings.Instance.MetadataPropertyHandling;
                        return settings;
                    });
                    cfg.UseNewtonsoftJsonSerializer();
                    cfg.ConfigureEndpoints(context);
                });
            }
            else
            {
                configure.UsingInMemory((context, cfg) =>
                {
                    cfg.ConfigureNewtonsoftJsonSerializer(settings =>
                    {
                        settings.TypeNameHandling = SerializerSettings.Instance.TypeNameHandling;
                        settings.MetadataPropertyHandling = SerializerSettings.Instance.MetadataPropertyHandling;
                        return settings;
                    });
                    cfg.UseNewtonsoftJsonSerializer();
                    cfg.ConfigureEndpoints(context);
                });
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

        services.AddScoped<IScopedTenantContext, ScopedTenantContext>();
        services.TryAddScoped<ICurrentTenant, CurrentTenant>();
        services.AddScoped<IScopedLedgerContext, ScopedLedgerContext>();
        services.TryAddScoped<ICurrentLedger, CurrentLedger>();
        services.TryAddScoped<ICurrentUser, CurrentUser>();
        services.TryAddScoped<ICategoryLocalization, CategoryLocalizationService>();

        services.AddTransient<IClaimsTransformation, KeycloakRoleClaimsTransformation>();

        AddOpenTelemetry(services, configuration);

        return services;
    }

    private static void AddOpenTelemetry(IServiceCollection services, IConfiguration configuration)
    {
        string? otlpEndpoint = configuration["OpenTelemetry:OtlpEndpoint"]
            ?? Environment.GetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT");

        services.AddOpenTelemetry()
            .ConfigureResource(r => r.AddService(
                serviceName: "Finance.Api",
                serviceVersion: typeof(InfrastructureConfiguration).Assembly.GetName().Version?.ToString() ?? "1.0.0"))
            .WithTracing(tracing =>
            {
                tracing
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddEntityFrameworkCoreInstrumentation()
                    .AddNpgsql()
                    .AddSource("MassTransit")
                    .AddSource("Finance.OutboxJobs");
                if (!string.IsNullOrEmpty(otlpEndpoint))
                {
                    tracing.AddOtlpExporter(opts => opts.Endpoint = new Uri(otlpEndpoint));
                }
            })
            .WithMetrics(metrics =>
            {
                metrics
                    .AddMeter("Finance.Operacional")
                    .AddMeter("Finance.FinancialInsights")
                    .AddAspNetCoreInstrumentation()
                    .AddRuntimeInstrumentation();
                if (!string.IsNullOrEmpty(otlpEndpoint))
                {
                    metrics.AddOtlpExporter(opts => opts.Endpoint = new Uri(otlpEndpoint));
                }
            });
    }

    /// <summary>
    /// Registers OpenTelemetry tracing (and metrics) for a worker/console host. Use when the process does not use AddInfrastructure (e.g. Finance.Worker).
    /// Reads endpoint from OpenTelemetry:OtlpEndpoint or OTEL_EXPORTER_OTLP_ENDPOINT.
    /// </summary>
    public static IServiceCollection AddOpenTelemetryForWorker(this IServiceCollection services, IConfiguration configuration, string serviceName = "Finance.Worker")
    {
        string? otlpEndpoint = configuration["OpenTelemetry:OtlpEndpoint"]
            ?? Environment.GetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT");

        services.AddOpenTelemetry()
            .ConfigureResource(r => r.AddService(
                serviceName,
                serviceVersion: typeof(InfrastructureConfiguration).Assembly.GetName().Version?.ToString() ?? "1.0.0"))
            .WithTracing(tracing =>
            {
                tracing.AddSource("Finance.Worker");
                tracing.AddHttpClientInstrumentation();
                if (!string.IsNullOrEmpty(otlpEndpoint))
                {
                    tracing.AddOtlpExporter(opts => opts.Endpoint = new Uri(otlpEndpoint));
                }
            })
            .WithMetrics(metrics =>
            {
                metrics.AddRuntimeInstrumentation();
                if (!string.IsNullOrEmpty(otlpEndpoint))
                {
                    metrics.AddOtlpExporter(opts => opts.Endpoint = new Uri(otlpEndpoint));
                }
            });

        return services;
    }

    /// <summary>
    /// Registers IDateTimeProvider for use in workers or tests when full infrastructure is not needed.
    /// </summary>
    public static IServiceCollection AddClock(this IServiceCollection services)
    {
        services.TryAddSingleton<IDateTimeProvider, Clock.DateTimeProvider>();
        return services;
    }
}
