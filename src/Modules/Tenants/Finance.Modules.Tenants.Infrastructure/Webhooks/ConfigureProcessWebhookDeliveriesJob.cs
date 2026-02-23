using Microsoft.Extensions.Options;
using Quartz;

namespace Finance.Modules.Tenants.Infrastructure.Webhooks;

internal sealed class ConfigureProcessWebhookDeliveriesJob(IOptions<WebhookOptions> options)
    : IConfigureOptions<QuartzOptions>
{
    public void Configure(QuartzOptions quartzOptions)
    {
        string jobName = typeof(ProcessWebhookDeliveriesJob).FullName!;
        int intervalSeconds = options.Value.DeliveryJobIntervalSeconds;

        quartzOptions
            .AddJob<ProcessWebhookDeliveriesJob>(configure => configure.WithIdentity(jobName))
            .AddTrigger(configure =>
                configure
                    .ForJob(jobName)
                    .WithSimpleSchedule(schedule =>
                        schedule.WithIntervalInSeconds(intervalSeconds).RepeatForever()));
    }
}
