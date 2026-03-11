using System.Globalization;
using System.Reflection;
using Finance.Api.Extensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Finance.Api.Middleware;
using Finance.Common.Application;
using Finance.Common.Infrastructure;
using Finance.Common.Infrastructure.Configuration;
using Finance.Common.Presentation.Endpoints;
using Finance.Modules.Reporting.Application;
using Finance.Modules.Cash.Infrastructure;
using Finance.Modules.CreditCards.Infrastructure;
using Finance.Modules.Pockets.Infrastructure;
using Finance.Modules.Taxonomy.Infrastructure;
using Finance.Modules.Imports.Infrastructure;
using Finance.Modules.Attachments.Infrastructure;
using Finance.Modules.Budgets.Infrastructure;
using Finance.Modules.Reminders.Infrastructure;
using Finance.Modules.Reporting.Infrastructure;
using Finance.Modules.Reporting.Infrastructure.HealthChecks;
using Finance.Modules.Tenancy.Application;
using Finance.Modules.Tenancy.Infrastructure;
using Finance.Modules.Tenancy.Application.Entitlements;
using Finance.Modules.Tenancy.Domain.Plans;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.OpenApi;
using Scalar.AspNetCore;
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
    Finance.Modules.Tenancy.Application.AssemblyReference.Assembly,
    Finance.Modules.Reporting.Application.AssemblyReference.Assembly,
    Finance.Modules.Cash.Application.AssemblyReference.Assembly,
    Finance.Modules.CreditCards.Application.AssemblyReference.Assembly,
    Finance.Modules.Taxonomy.Application.AssemblyReference.Assembly,
    Finance.Modules.Pockets.Application.AssemblyReference.Assembly,
    Finance.Modules.Imports.Application.AssemblyReference.Assembly,
    Finance.Modules.Attachments.Application.AssemblyReference.Assembly,
    Finance.Modules.Reminders.Application.AssemblyReference.Assembly,
    Finance.Modules.Budgets.Application.AssemblyReference.Assembly
];

builder.Services.AddApplication(moduleApplicationAssemblies);

string databaseConnectionString = builder.Configuration.GetConnectionStringOrThrow("Database");

builder.Services.AddInfrastructure(builder.Configuration, ReportingModule.ConfigureConsumers, TenancyModule.ConfigureConsumers, CashModule.ConfigureConsumers, CreditCardsModule.ConfigureConsumers);

IHealthChecksBuilder hc = builder.Services.AddHealthChecks()
    .AddNpgSql(databaseConnectionString)
    .AddReportingHealthChecks();
if (builder.Configuration.GetConnectionString("Cache") is string redis && redis.Length > 0)
{
    hc.AddRedis(redis);
}


builder.Configuration.AddModuleConfiguration(["tenancy", "cash", "reporting"]);

builder.Services.AddTenancyModule(builder.Configuration);

builder.Services.AddReportingModule(builder.Configuration);

builder.Services.AddCashModule(builder.Configuration);
builder.Services.AddCreditCardsModule(builder.Configuration);
builder.Services.AddTaxonomyModule(builder.Configuration);
builder.Services.AddPocketsModule(builder.Configuration);
builder.Services.AddImportsModule(builder.Configuration);
builder.Services.AddAttachmentsModule(builder.Configuration);
builder.Services.AddBudgetsModule(builder.Configuration);
builder.Services.AddRemindersModule(builder.Configuration);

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
            if (path == "/health" || path.StartsWith("/scalar", StringComparison.OrdinalIgnoreCase) || path.StartsWith("/swagger", StringComparison.OrdinalIgnoreCase) || path.StartsWith("/openapi", StringComparison.OrdinalIgnoreCase))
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

            IEntitlementsProvider? entitlementsProvider = context.RequestServices.GetService<IEntitlementsProvider>();
            if (entitlementsProvider is null)
            {
                int defaultLimit = isSensitiveEndpoint ? Math.Min(anonSensitive, sensitiveCap) : freeLimit;
                return RateLimitPartition.GetFixedWindowLimiter(tenantId, _ => new FixedWindowRateLimiterOptions
                {
                    Window = TimeSpan.FromMinutes(1),
                    PermitLimit = defaultLimit
                });
            }

            EntitlementsResult? entitlements = entitlementsProvider.GetEntitlementsAsync(tenantGuid, default).GetAwaiter().GetResult();
            string planCode = entitlements?.PlanCode ?? PlanCodes.Free;
            int limit = planCode switch
            {
                PlanCodes.PfPlus => proLimit,
                PlanCodes.Business or PlanCodes.BusinessPlus => businessLimit,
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
    string? relative = null;
    if (path.StartsWith("/api/v1/", StringComparison.OrdinalIgnoreCase))
    {
        relative = path["/api/v1/".Length..].TrimStart('/');
    }
    else if (path.StartsWith("/v1/", StringComparison.OrdinalIgnoreCase))
    {
        relative = path["/v1/".Length..].TrimStart('/');
    }

    if (string.IsNullOrEmpty(relative))
    {
        return false;
    }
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

// Warmup JWT config quando JwksUriOverride está configurado (evita IDX10500 no primeiro request)
string? jwksOverride = builder.Configuration["Authentication:JwksUriOverride"]?.Trim();
if (!string.IsNullOrEmpty(jwksOverride))
{
    try
    {
        using IServiceScope scope = app.Services.CreateScope();
        IOptions<JwtBearerOptions> jwtOptions = scope.ServiceProvider.GetRequiredService<IOptions<JwtBearerOptions>>();
        if (jwtOptions.Value.ConfigurationManager != null)
        {
            _ = await jwtOptions.Value.ConfigurationManager.GetConfigurationAsync(CancellationToken.None);
            Log.Information("JWT configuration preloaded from {JwksUri}", jwksOverride);
        }
        else
        {
            Log.Warning("JwksUriOverride configurado mas ConfigurationManager é null - verifique se a imagem inclui InternalJwksConfigurationRetriever");
        }
    }
    catch (Exception ex)
    {
        Log.Error(ex, "JWT configuration warmup failed - auth will fail until Keycloak at {JwksUri} is reachable", jwksOverride);
    }
}

app.UseForwardedHeaders();

string? pathBase = builder.Configuration["PathBase"]?.Trim();
string pathBaseNormalized = string.Empty;
if (!string.IsNullOrEmpty(pathBase))
{
    pathBaseNormalized = pathBase.StartsWith('/') ? pathBase : $"/{pathBase}";
}
if (pathBaseNormalized.Length > 0)
{
    app.UsePathBase(pathBaseNormalized);
}

CultureInfo[] supportedCultures = new[] { new CultureInfo("pt-BR"), new CultureInfo("en-US") };
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("pt-BR"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
});

app.MapOpenApi().AllowAnonymous();

// Scalar 2.0+ já considera PathBase automaticamente — usar só o caminho relativo para evitar /api/api/...
string openApiPattern = "/openapi/{documentName}.json";

app.MapGet("/swagger", (HttpContext context) =>
{
    string pathBase = context.Request.PathBase.Value ?? string.Empty;
    string redirectTo = string.IsNullOrEmpty(pathBase) ? "/scalar" : $"{pathBase.TrimEnd('/')}/scalar";
    return Results.Redirect(redirectTo);
}).AllowAnonymous();

app.MapScalarApiReference(options =>
{
    options.WithTitle("Finance API")
        .ForceDarkMode()
        .ShowOperationId()
        .ExpandAllTags()
        .SortTagsAlphabetically()
        .SortOperationsByMethod()
        .PreserveSchemaPropertyOrder()
        .WithOpenApiRoutePattern(openApiPattern)
        .AddDocument("v1", "Finance API v1");
}).AllowAnonymous();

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
app.UseLedgerContext();

app.UseRateLimiter();

app.UseAuthorization();

// Com PathBase=api (ex.: contaclara.app/api), MapGroup deve ser "v1" para evitar /api/api/v1.
string apiPrefix = pathBaseNormalized.Length > 0 ? "v1" : "/api/v1";
RouteGroupBuilder apiV1 = app.MapGroup(apiPrefix);
app.MapEndpoints(apiV1);

await app.RunAsync();

public partial class Program
{
    protected Program() { }
}
