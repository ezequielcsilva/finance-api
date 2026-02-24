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
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using Serilog;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, config) => config.ReadFrom.Configuration(context.Configuration));

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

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
                int anonLimit = isSensitiveEndpoint ? 5 : 30;
                return RateLimitPartition.GetFixedWindowLimiter("anon", _ => new FixedWindowRateLimiterOptions
                {
                    Window = TimeSpan.FromMinutes(1),
                    PermitLimit = anonLimit
                });
            }

            ISubscriptionRepository? repo = context.RequestServices.GetService<ISubscriptionRepository>();
            if (repo is null)
            {
                int defaultLimit = isSensitiveEndpoint ? 5 : 60;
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
                Plan.Free => 60,
                Plan.Pro => 200,
                Plan.Business => 500,
                _ => 60
            };

            if (isSensitiveEndpoint)
            {
                limit = Math.Min(limit, 10);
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

CultureInfo[] supportedCultures = new[] { new CultureInfo("pt-BR"), new CultureInfo("en-US") };
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("pt-BR"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
});

if (app.Environment.IsDevelopment() || app.Environment.EnvironmentName == "IntegrationTest")
{
    app.MapOpenApi().AllowAnonymous();
    if (app.Environment.IsDevelopment())
    {
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/openapi/v1.json", "v1");
        });
    }

    app.ApplyMigrations();
}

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
