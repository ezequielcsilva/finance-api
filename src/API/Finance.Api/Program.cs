using System.Globalization;
using System.Reflection;
using Finance.Api.Extensions;
using Finance.Api.Middleware;
using Finance.Common.Application;
using Finance.Common.Infrastructure;
using Finance.Common.Infrastructure.Configuration;
using Finance.Common.Presentation.Endpoints;
using Finance.Modules.Analytics.Application;
using Finance.Modules.Analytics.Infrastructure;
using Finance.Modules.Ledgers.Application;
using Finance.Modules.Ledgers.Infrastructure;
using Finance.Modules.Receivables.Application;
using Finance.Modules.Receivables.Infrastructure;
using Finance.Modules.Tenants.Application;
using Finance.Modules.Tenants.Infrastructure;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Localization;
using Serilog;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, config) => config.ReadFrom.Configuration(context.Configuration));

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerDocumentation();

Assembly[] moduleApplicationAssemblies =
[
    Finance.Modules.Tenants.Application.AssemblyReference.Assembly,
    Finance.Modules.Ledgers.Application.AssemblyReference.Assembly,
    Finance.Modules.Analytics.Application.AssemblyReference.Assembly,
    Finance.Modules.Receivables.Application.AssemblyReference.Assembly
];

builder.Services.AddApplication(moduleApplicationAssemblies);

string databaseConnectionString = builder.Configuration.GetConnectionStringOrThrow("Database");

builder.Services.AddInfrastructure(builder.Configuration, LedgerModule.ConfigureConsumers, AnalyticsModule.ConfigureConsumers);

IHealthChecksBuilder hc = builder.Services.AddHealthChecks().AddNpgSql(databaseConnectionString);
if (builder.Configuration.GetConnectionString("Cache") is string redis && redis.Length > 0)
{
    hc.AddRedis(redis);
}


builder.Configuration.AddModuleConfiguration(["tenants", "ledger", "analytics"]);

builder.Services.AddTenantsModule(builder.Configuration);

builder.Services.AddLedgerModule(builder.Configuration);

builder.Services.AddAnalyticsModule(builder.Configuration);

builder.Services.AddReceivablesModule(builder.Configuration);

builder.Services.AddEndpoints(typeof(Program).Assembly);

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
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.ApplyMigrations();
}

app.MapHealthChecks("health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

app.UseSerilogRequestLogging();

app.UseExceptionHandler();

app.UseAuthentication();

app.UseTenantContext();

app.UseAuthorization();

app.MapEndpoints();

await app.RunAsync();

public partial class Program;
