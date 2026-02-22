using Microsoft.Extensions.Options;
using Quartz;

namespace Finance.Modules.Analytics.Infrastructure.Inbox;

internal sealed class ConfigureProcessAnalyticsInboxJob(IOptions<AnalyticsInboxOptions> inboxOptions)
    : IConfigureOptions<QuartzOptions>
{
    private readonly AnalyticsInboxOptions _inboxOptions = inboxOptions.Value;

    public void Configure(QuartzOptions options)
    {
        string jobName = typeof(ProcessAnalyticsInboxJob).FullName!;

        options
            .AddJob<ProcessAnalyticsInboxJob>(configure => configure.WithIdentity(jobName))
            .AddTrigger(configure =>
                configure
                    .ForJob(jobName)
                    .WithSimpleSchedule(schedule =>
                        schedule.WithIntervalInSeconds(_inboxOptions.IntervalInSeconds).RepeatForever()));
    }
}
