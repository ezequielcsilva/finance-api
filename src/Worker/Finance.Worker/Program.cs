using Finance.Worker.HostedServices;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

builder.Services.AddHostedService<DailySnapshotWorker>();

IHost host = builder.Build();

host.Run();
