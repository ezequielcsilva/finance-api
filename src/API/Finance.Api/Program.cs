using Finance.Api.Extensions;
using Finance.Api.Middleware;
using Finance.Common.Application;
using Finance.Common.Infrastructure;
using Finance.Common.Infrastructure.Configuration;
using Finance.Common.Presentation.Endpoints;
using Finance.Modules.Analytics.Infrastructure;
using Finance.Modules.Ledger.Infrastructure;
using Finance.Modules.Tenancy.Infrastructure;
using HealthChecks.UI.Client;
using System.Globalization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Localization;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerDocumentation();

builder.Services.AddApplication();

string databaseConnectionString = builder.Configuration.GetConnectionStringOrThrow("Database");

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddHealthChecks()
    .AddNpgSql(databaseConnectionString);

builder.Configuration.AddModuleConfiguration(["tenancy", "ledger", "analytics"]);

builder.Services.AddTenancyModule(builder.Configuration);

builder.Services.AddLedgerModule(builder.Configuration);

builder.Services.AddAnalyticsModule(builder.Configuration);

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
