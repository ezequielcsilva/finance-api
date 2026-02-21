using System.Globalization;
using Finance.Api.Extensions;
using Finance.Api.Middleware;
using Finance.Common.Application;
using Finance.Common.Infrastructure;
using Finance.Common.Infrastructure.Configuration;
using Finance.Common.Presentation.Endpoints;
using Finance.Modules.Analytics.Application;
using Finance.Modules.Analytics.Infrastructure;
using Finance.Modules.Ledger.Application;
using Finance.Modules.Ledger.Infrastructure;
using Finance.Modules.Tenancy.Application;
using Finance.Modules.Tenancy.Infrastructure;
using HealthChecks.UI.Client;
using AspNetCore.HealthChecks.NpgSql;
using AspNetCore.HealthChecks.Redis;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Localization;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerDocumentation();

Assembly[] moduleApplicationAssemblies =
[
    Finance.Modules.Tenancy.Application.AssemblyReference.Assembly,
    Finance.Modules.Ledger.Application.AssemblyReference.Assembly,
    Finance.Modules.Analytics.Application.AssemblyReference.Assembly
];

builder.Services.AddApplication(moduleApplicationAssemblies);

string databaseConnectionString = builder.Configuration.GetConnectionStringOrThrow("Database");

builder.Services.AddInfrastructure(builder.Configuration, LedgerModule.ConfigureConsumers);

var healthChecksBuilder = builder.Services.AddHealthChecks()
    .AddNpgSql(databaseConnectionString);

string? redisConnectionString = builder.Configuration.GetConnectionString("Cache");
if (!string.IsNullOrEmpty(redisConnectionString))
{
    healthChecksBuilder.AddRedis(redisConnectionString);
}

builder.Configuration.AddModuleConfiguration(["tenancy", "ledger", "analytics"]);

builder.Services.AddTenancyModule(builder.Configuration);

builder.Services.AddLedgerModule(builder.Configuration);

builder.Services.AddAnalyticsModule(builder.Configuration);

builder.Services.AddEndpoints(typeof(Program).Assembly);

builder.Services.AddLocalization();

WebApplication app = builder.Build();

var supportedCultures = new[] { new CultureInfo("pt-BR"), new CultureInfo("en-US") };
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("pt-BR"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    app.ApplyMigrations();
}

app.MapHealthChecks("health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

app.UseExceptionHandler();

app.UseAuthentication();

app.UseAuthorization();

app.UseTenantRequirement();

app.MapEndpoints();

app.Run();

public partial class Program;
