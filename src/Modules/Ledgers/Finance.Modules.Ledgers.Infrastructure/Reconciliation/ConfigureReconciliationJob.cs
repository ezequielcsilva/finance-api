using Microsoft.Extensions.Options;
using Quartz;

namespace Finance.Modules.Ledgers.Infrastructure.Reconciliation;

internal sealed class ConfigureReconciliationJob : IConfigureOptions<QuartzOptions>
{
    public void Configure(QuartzOptions options)
    {
        string jobName = typeof(ReconciliationJob).FullName!;

        options
            .AddJob<ReconciliationJob>(configure => configure.WithIdentity(jobName))
            .AddTrigger(configure =>
                configure
                    .ForJob(jobName)
                    .WithCronSchedule("0 0 2 * * ?")); // Daily at 02:00
    }
}
