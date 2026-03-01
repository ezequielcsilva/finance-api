using Microsoft.Extensions.Options;
using Quartz;

namespace Finance.Modules.Cash.Infrastructure.Recurring;

internal sealed class ConfigureProcessRecurringRulesJob : IConfigureOptions<QuartzOptions>
{
    public void Configure(QuartzOptions options)
    {
        string jobName = typeof(ProcessRecurringRulesJob).FullName!;

        options
            .AddJob<ProcessRecurringRulesJob>(configure => configure.WithIdentity(jobName))
            .AddTrigger(configure =>
                configure
                    .ForJob(jobName)
                    .WithCronSchedule("0 0 6 * * ?", schedule => schedule.InTimeZone(TimeZoneInfo.Utc)));
    }
}
