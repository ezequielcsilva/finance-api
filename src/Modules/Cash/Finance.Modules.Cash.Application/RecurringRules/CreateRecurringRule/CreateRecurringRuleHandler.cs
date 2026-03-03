using Finance.Common.Application.Clock;
using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Application.Validation;
using Finance.Common.Domain;
using Finance.Modules.Cash.Application.Abstractions.Data;
using Finance.Modules.Cash.Domain.Accounts;
using Finance.Modules.Cash.Domain.Recurring;

namespace Finance.Modules.Cash.Application.RecurringRules.CreateRecurringRule;

public sealed class CreateRecurringRuleHandler(
    IRecurringRuleRepository repository,
    IAccountRepository accountRepository,
    IUnitOfWork unitOfWork,
    ICurrentTenant currentTenant,
    IDateTimeProvider dateTimeProvider,
    ICardExistenceValidator cardExistenceValidator,
    ICategoryExistenceValidator categoryValidator) : ICommandHandler<CreateRecurringRuleCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateRecurringRuleCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();

        bool hasAccount = request.AccountId.HasValue && request.AccountId.Value != Guid.Empty;
        bool hasCard = request.CreditCardId.HasValue && request.CreditCardId.Value != Guid.Empty;
        if (hasAccount == hasCard)
        {
            return Result.Failure<Guid>(Error.Validation("RecurringRule.InvalidTarget", "Exactly one of AccountId or CreditCardId must be provided."));
        }

        if (hasAccount)
        {
            Account? account = await accountRepository.FindByIdAsync(tenantId, request.AccountId!.Value, cancellationToken);
            if (account is null)
            {
                return Result.Failure<Guid>(Error.NotFound("Account.NotFound", "Account not found"));
            }

            if (account.AccountType == AccountType.Pocket)
            {
                return Result.Failure<Guid>(Error.Validation("RecurringRule.InvalidAccount", "Recurring rules cannot target Pocket accounts."));
            }
        }
        else
        {
            if (!await cardExistenceValidator.ExistsAsync(tenantId, request.CreditCardId!.Value, cancellationToken))
            {
                return Result.Failure<Guid>(Error.NotFound("Card.NotFound", "Credit card not found"));
            }
        }

        if (request.CategoryId.HasValue && request.CategoryId.Value != Guid.Empty)
        {
            bool isCardRule = request.CreditCardId.HasValue && request.CreditCardId.Value != Guid.Empty;
            int expectedType;
            if (isCardRule)
            {
                expectedType = 0; // Expense — categorias de saída compartilhadas
            }
            else
            {
                expectedType = request.Amount > 0 ? 1 : 0; // Income : Expense
            }
            if (!await categoryValidator.ExistsForTypeAsync(tenantId, request.CategoryId.Value, expectedType, cancellationToken))
            {
                return Result.Failure<Guid>(Error.Validation("Category.InvalidType", "Category must exist and match the rule type (Income or Expense)."));
            }
        }

        try
        {
            bool isCardRule = request.CreditCardId.HasValue && request.CreditCardId.Value != Guid.Empty;
            RecurrenceFrequency frequency = isCardRule ? RecurrenceFrequency.Monthly : request.Frequency;
            DateTime? endDateUtc = isCardRule ? null : request.EndDateUtc;

            var rule = RecurringRule.Create(
                tenantId,
                request.AccountId,
                request.CreditCardId,
                request.Amount,
                request.Description,
                frequency,
                request.StartDateUtc,
                dateTimeProvider.UtcNow,
                endDateUtc,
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
            string code = ex.Message.Contains("incompatible", StringComparison.OrdinalIgnoreCase)
                ? "RecurringRule.StartDateIncompatibleWithRule"
                : "RecurringRule.Validation";
            return Result.Failure<Guid>(Error.Validation(code, ex.Message));
        }
    }
}
