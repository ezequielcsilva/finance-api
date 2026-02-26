using System.Globalization;
using System.Reflection;
using Finance.Api.Extensions;
using Finance.Api.Middleware;
using Finance.Common.Application;
using Finance.Common.Infrastructure;
using Finance.Common.Infrastructure.Configuration;
using Finance.Common.Presentation.Endpoints;
using Finance.Modules.Analytics.Application;
using Finance.Modules.Analytics.Infrastructure.HealthChecks;
using Finance.Modules.Analytics.Infrastructure;
using Finance.Modules.Ledgers.Application;
using Finance.Modules.Ledgers.Infrastructure.HealthChecks;
using Finance.Modules.Ledgers.Infrastructure;
using Finance.Modules.Products.Application;
using Finance.Modules.Products.Infrastructure;
using Finance.Modules.Receivables.Application;
using Finance.Modules.Receivables.Infrastructure;
using Finance.Modules.Tenants.Application;
using Finance.Modules.Tenants.Infrastructure;
using Finance.Modules.Tenants.Application.Subscriptions;
using Finance.Modules.Tenants.Domain;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using Serilog;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, config) => config.ReadFrom.Configuration(context.Configuration));

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor |
        ForwardedHeaders.XForwardedProto |
        ForwardedHeaders.XForwardedHost;

    // Homelab/proxy reverse sem IP fixo confiável definido.
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApiDocumentation();

Assembly[] moduleApplicationAssemblies =
[
    Finance.Modules.Tenants.Application.AssemblyReference.Assembly,
    Finance.Modules.Ledgers.Application.AssemblyReference.Assembly,
    Finance.Modules.Analytics.Application.AssemblyReference.Assembly,
    Finance.Modules.Receivables.Application.AssemblyReference.Assembly,
    Finance.Modules.Products.Application.AssemblyReference.Assembly
];

builder.Services.AddApplication(moduleApplicationAssemblies);

string databaseConnectionString = builder.Configuration.GetConnectionStringOrThrow("Database");

builder.Services.AddInfrastructure(builder.Configuration, LedgerModule.ConfigureConsumers, AnalyticsModule.ConfigureConsumers, TenantsModule.ConfigureConsumers);

IHealthChecksBuilder hc = builder.Services.AddHealthChecks()
    .AddNpgSql(databaseConnectionString)
    .AddLedgerHealthChecks()
    .AddAnalyticsHealthChecks();
if (builder.Configuration.GetConnectionString("Cache") is string redis && redis.Length > 0)
{
    hc.AddRedis(redis);
}


builder.Configuration.AddModuleConfiguration(["tenants", "ledger", "analytics"]);

builder.Services.AddTenantsModule(builder.Configuration);

builder.Services.AddLedgerModule(builder.Configuration);

builder.Services.AddAnalyticsModule(builder.Configuration);

builder.Services.AddReceivablesModule(builder.Configuration);
builder.Services.AddProductsModule(builder.Configuration);

string[] corsOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? ["http://localhost:5173", "http://localhost:3000"];
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(corsOrigins)
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
    });
});

builder.Services.AddEndpoints(typeof(Program).Assembly);

IConfiguration rateConfig = builder.Configuration;
int anonLimit = rateConfig.GetValue("RateLimiting:AnonymousPerMinute", 150);
int anonSensitive = rateConfig.GetValue("RateLimiting:AnonymousSensitivePerMinute", 15);
int freeLimit = rateConfig.GetValue("RateLimiting:TenantFreePerMinute", 150);
int proLimit = rateConfig.GetValue("RateLimiting:TenantProPerMinute", 300);
int businessLimit = rateConfig.GetValue("RateLimiting:TenantBusinessPerMinute", 600);
int sensitiveCap = rateConfig.GetValue("RateLimiting:SensitiveCapPerMinute", 30);

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
        {
            string path = context.Request.Path.Value ?? string.Empty;
            if (path == "/health" || path.StartsWith("/swagger", StringComparison.OrdinalIgnoreCase) || path.StartsWith("/openapi", StringComparison.OrdinalIgnoreCase))
            {
                return RateLimitPartition.GetNoLimiter("_excluded");
            }

            bool isSensitiveEndpoint = IsSensitiveEndpoint(path, context.Request.Method);

            string tenantId = context.Request.Headers["X-Tenant-Id"].FirstOrDefault() ?? string.Empty;
            if (string.IsNullOrEmpty(tenantId) || !Guid.TryParse(tenantId, out Guid tenantGuid))
            {
                int anonPermitLimit = isSensitiveEndpoint ? anonSensitive : anonLimit;
                return RateLimitPartition.GetFixedWindowLimiter("anon", _ => new FixedWindowRateLimiterOptions
                {
                    Window = TimeSpan.FromMinutes(1),
                    PermitLimit = anonPermitLimit
                });
            }

            ISubscriptionRepository? repo = context.RequestServices.GetService<ISubscriptionRepository>();
            if (repo is null)
            {
                int defaultLimit = isSensitiveEndpoint ? Math.Min(anonSensitive, sensitiveCap) : freeLimit;
                return RateLimitPartition.GetFixedWindowLimiter(tenantId, _ => new FixedWindowRateLimiterOptions
                {
                    Window = TimeSpan.FromMinutes(1),
                    PermitLimit = defaultLimit
                });
            }

            Subscription? sub = repo.GetActiveByTenantIdAsync(tenantGuid, default).GetAwaiter().GetResult();
            Plan plan = sub?.Plan ?? Plan.Free;
            int limit = plan switch
            {
                Plan.Free => freeLimit,
                Plan.Pro => proLimit,
                Plan.Business => businessLimit,
                _ => freeLimit
            };

            if (isSensitiveEndpoint)
            {
                limit = Math.Min(limit, sensitiveCap);
            }

            return RateLimitPartition.GetFixedWindowLimiter(tenantId, _ => new FixedWindowRateLimiterOptions
            {
                Window = TimeSpan.FromMinutes(1),
                PermitLimit = limit
            });
        });
});

static bool IsSensitiveEndpoint(string path, string method)
{
    if (string.IsNullOrEmpty(path) || !path.StartsWith("/api/v1/", StringComparison.OrdinalIgnoreCase))
    {
        return false;
    }

    string relative = path["/api/v1/".Length..].TrimStart('/');
    return relative.Equals("auth/login", StringComparison.OrdinalIgnoreCase) ||
           relative.Equals("auth/register", StringComparison.OrdinalIgnoreCase) ||
           relative.Equals("auth/forgot-password", StringComparison.OrdinalIgnoreCase) ||
           relative.StartsWith("import/upload", StringComparison.OrdinalIgnoreCase) ||
           relative.StartsWith("webhooks", StringComparison.OrdinalIgnoreCase) && (method == "POST" || method == "PATCH") ||
           relative.Equals("advice/generate", StringComparison.OrdinalIgnoreCase) ||
           relative.Equals("tenants", StringComparison.OrdinalIgnoreCase) ||
           relative.Equals("memberships", StringComparison.OrdinalIgnoreCase) ||
           relative.StartsWith("memberships/", StringComparison.OrdinalIgnoreCase) ||
           relative.Equals("transfers/pj-to-pf", StringComparison.OrdinalIgnoreCase);
}

builder.Services.AddLocalization();

WebApplication app = builder.Build();
app.UseForwardedHeaders();

CultureInfo[] supportedCultures = new[] { new CultureInfo("pt-BR"), new CultureInfo("en-US") };
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("pt-BR"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
});

/*
if (app.Environment.IsDevelopment() || app.Environment.EnvironmentName == "IntegrationTest")
{
    app.MapOpenApi().AllowAnonymous();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "v1");
    });
    
} */

app.MapOpenApi().AllowAnonymous();

app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/openapi/v1.json", "v1");
});

// Migrations em todos os ambientes para o deploy manter o schema atualizado (Dev, IntegrationTest e Production).
app.ApplyMigrations();

app.MapHealthChecks("health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
}).DisableRateLimiting();

app.UseSerilogRequestLogging();

app.UseExceptionHandler();

app.UseCors();

app.UseMiddleware<SecurityAuditMiddleware>();
app.UseMiddleware<LgpdDataAccessAuditMiddleware>();

app.UseAuthentication();

app.UseTenantContext();

app.UseRateLimiter();

app.UseAuthorization();

RouteGroupBuilder apiV1 = app.MapGroup("/api/v1");
app.MapEndpoints(apiV1);

await app.RunAsync();

public partial class Program;
