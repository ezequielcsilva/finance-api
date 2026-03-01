using Microsoft.Extensions.Options;
using Quartz;

namespace Finance.Modules.Cash.Infrastructure.Outbox;

internal sealed class ConfigureProcessCashOutboxJob(IOptions<CashOutboxOptions> outboxOptions)
    : IConfigureOptions<QuartzOptions>
{
    private readonly CashOutboxOptions _outboxOptions = outboxOptions.Value;

    public void Configure(QuartzOptions options)
    {
        string jobName = typeof(ProcessCashOutboxJob).FullName!;

        options
            .AddJob<ProcessCashOutboxJob>(configure => configure.WithIdentity(jobName))
            .AddTrigger(configure =>
                configure
                    .ForJob(jobName)
                    .WithSimpleSchedule(schedule =>
                        schedule.WithIntervalInSeconds(_outboxOptions.IntervalInSeconds).RepeatForever()));
    }
}
