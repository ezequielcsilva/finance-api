using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Cash.Application.Abstractions.Data;
using Finance.Modules.Cash.Domain.Accounts;
using Finance.Modules.Cash.Domain.Recurring;

namespace Finance.Modules.Cash.Application.RecurringRules.CreateRecurringRule;

public sealed class CreateRecurringRuleHandler(
    IRecurringRuleRepository repository,
    IAccountRepository accountRepository,
    IUnitOfWork unitOfWork,
    ICurrentTenant currentTenant) : ICommandHandler<CreateRecurringRuleCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateRecurringRuleCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();

        Account? account = await accountRepository.FindByIdAsync(tenantId, request.AccountId, cancellationToken);
        if (account is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Account.NotFound", "Account not found"));
        }

        if (account.AccountType == AccountType.Pocket)
        {
            return Result.Failure<Guid>(Error.Validation("RecurringRule.InvalidAccount", "Recurring rules cannot target Pocket accounts."));
        }

        try
        {
            var rule = RecurringRule.Create(
                tenantId,
                request.AccountId,
                request.Amount,
                request.Description,
                request.Frequency,
                request.StartDateUtc,
                request.EndDateUtc,
                request.DayOfWeek,
                request.DayOfMonth,
                request.MonthOfYear,
                request.CategoryId,
                request.Notes);

            await repository.AddAsync(rule, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(rule.Id);
        }
        catch (ArgumentException ex)
        {
            return Result.Failure<Guid>(Error.Validation("RecurringRule.Validation", ex.Message));
        }
    }
}
