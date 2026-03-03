using Finance.Common.Application.Clock;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Cash.Application.RecurringRules;
using Finance.Modules.Cash.Domain.Recurring;
using Finance.Modules.Cash.Infrastructure.Database;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Finance.Modules.Cash.Infrastructure.Recurring;

[DisallowConcurrentExecution]
internal sealed class ProcessRecurringRulesJob(
    IServiceScopeFactory serviceScopeFactory,
    IDateTimeProvider dateTimeProvider,
    ILogger<ProcessRecurringRulesJob> logger) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        logger.LogInformation("Cash - Beginning to process recurring rules");

        DateTime now = dateTimeProvider.UtcNow;

        using IServiceScope scope = serviceScopeFactory.CreateScope();
        IRecurringRuleRepository repository = scope.ServiceProvider.GetRequiredService<IRecurringRuleRepository>();
        IReadOnlyList<RecurringRule> dueRules = await repository.GetDueRulesAsync(now, context.CancellationToken);

        if (dueRules.Count == 0)
        {
            logger.LogDebug("Cash - No recurring rules due");
            return;
        }

        IReadOnlyList<IRecurringRuleProcessor> processors = scope.ServiceProvider.GetServices<IRecurringRuleProcessor>().ToList();
        CashDbContext cashDbContext = scope.ServiceProvider.GetRequiredService<CashDbContext>();

        int processed = 0;
        foreach (RecurringRule rule in dueRules)
        {
            try
            {
                IRecurringRuleProcessor? processor = processors.FirstOrDefault(p => p.CanProcess(rule));
                if (processor is null)
                {
                    logger.LogWarning("Recurring rule {RuleId} has no processor (AccountId={AccountId}, CreditCardId={CreditCardId})",
                        rule.Id, rule.AccountId, rule.CreditCardId);
                    continue;
                }

                if (rule.IsCreditCardRule)
                {
                    Finance.Modules.CreditCards.Infrastructure.Database.CreditCardsDbContext creditCardsDbContext = scope.ServiceProvider.GetRequiredService<Finance.Modules.CreditCards.Infrastructure.Database.CreditCardsDbContext>();
                    await processor.ProcessAsync(rule, scope.ServiceProvider, context.CancellationToken);
                    rule.AdvanceNextOccurrence();
                    await creditCardsDbContext.SaveChangesAsync(context.CancellationToken);
                    await cashDbContext.SaveChangesAsync(context.CancellationToken);
                }
                else
                {
                    await processor.ProcessAsync(rule, scope.ServiceProvider, context.CancellationToken);
                    rule.AdvanceNextOccurrence();
                    await cashDbContext.SaveChangesAsync(context.CancellationToken);
                }

                processed++;
            }
            catch (Exception ex)
            {
                if (logger.IsEnabled(LogLevel.Error))
                {
                    logger.LogError(ex, "Cash - Failed to process recurring rule {RuleId} for tenant {TenantId}",
                        rule.Id, rule.TenantId);
                }
            }
        }

        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation("Cash - Completed processing recurring rules ({Processed} processed)", processed);
        }
    }
}
