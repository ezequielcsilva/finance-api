using Microsoft.Extensions.Options;
using Quartz;

namespace Finance.Modules.Ledgers.Infrastructure.Lgpd;

internal sealed class ConfigureLgpdRetentionJob : IConfigureOptions<QuartzOptions>
{
    public void Configure(QuartzOptions options)
    {
        string jobName = typeof(LgpdRetentionJob).FullName!;

        options
            .AddJob<LgpdRetentionJob>(configure => configure.WithIdentity(jobName))
            .AddTrigger(configure =>
                configure
                    .ForJob(jobName)
                    .WithCronSchedule("0 0 3 * * ?")); // Daily at 03:00
    }
}
