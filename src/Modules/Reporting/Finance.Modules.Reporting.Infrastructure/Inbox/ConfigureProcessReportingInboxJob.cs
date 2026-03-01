using Microsoft.Extensions.Options;
using Quartz;

namespace Finance.Modules.Reporting.Infrastructure.Inbox;

internal sealed class ConfigureProcessReportingInboxJob(IOptions<ReportingInboxOptions> inboxOptions)
    : IConfigureOptions<QuartzOptions>
{
    private readonly ReportingInboxOptions _inboxOptions = inboxOptions.Value;

    public void Configure(QuartzOptions options)
    {
        string jobName = typeof(ProcessReportingInboxJob).FullName!;

        options
            .AddJob<ProcessReportingInboxJob>(configure => configure.WithIdentity(jobName))
            .AddTrigger(configure =>
                configure
                    .ForJob(jobName)
                    .WithSimpleSchedule(schedule =>
                        schedule.WithIntervalInSeconds(_inboxOptions.IntervalInSeconds).RepeatForever()));
    }
}
