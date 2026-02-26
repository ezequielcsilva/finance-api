using Finance.Common.Infrastructure;
using Finance.Worker.HostedServices;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

builder.Services.AddClock();
builder.Services.AddOpenTelemetryForWorker(builder.Configuration);
builder.Services.AddHostedService<DailySnapshotWorker>();

IHost host = builder.Build();

await host.RunAsync();
