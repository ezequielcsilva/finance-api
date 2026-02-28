using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Accounts.CreateAccount;
using Finance.Modules.Ledgers.Application.Ledgers.CreateLedger;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.Export.GetExportTransactions;

public sealed class GetExportTransactionsHandler : IQueryHandler<GetExportTransactionsQuery, IReadOnlyList<ExportTransactionDto>>
{
    private readonly IGetExportTransactionsRepository _repository;
    private readonly IAccountRepository _accountRepository;
    private readonly ILedgerRepository _ledgerRepository;
    private readonly ICurrentTenant _currentTenant;

    public GetExportTransactionsHandler(
        IGetExportTransactionsRepository repository,
        IAccountRepository accountRepository,
        ILedgerRepository ledgerRepository,
        ICurrentTenant currentTenant)
    {
        _repository = repository;
        _accountRepository = accountRepository;
        _ledgerRepository = ledgerRepository;
        _currentTenant = currentTenant;
    }

    public async Task<Result<IReadOnlyList<ExportTransactionDto>>> Handle(
        GetExportTransactionsQuery request,
        CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        if (request.AccountId.HasValue)
        {
            Account? account = await _accountRepository.FindByIdAsync(tenantId, request.AccountId.Value, cancellationToken).ConfigureAwait(false);
            if (account is null)
            {
                return Result.Failure<IReadOnlyList<ExportTransactionDto>>(
                    Error.NotFound("Account.NotFound", "Account not found"));
            }
        }

        if (request.LedgerId.HasValue)
        {
            Ledger? ledger = await _ledgerRepository.FindByIdAsync(tenantId, request.LedgerId.Value, cancellationToken).ConfigureAwait(false);
            if (ledger is null)
            {
                return Result.Failure<IReadOnlyList<ExportTransactionDto>>(
                    Error.NotFound("Ledger.NotFound", "Ledger not found"));
            }
        }

        if (request.From > request.To)
        {
            return Result.Failure<IReadOnlyList<ExportTransactionDto>>(
                Error.Validation("Export.InvalidRange", "From date must be before or equal to To date"));
        }

        int maxRangeDays = 365;
        if ((request.To.ToDateTime(TimeOnly.MinValue) - request.From.ToDateTime(TimeOnly.MinValue)).TotalDays > maxRangeDays)
        {
            return Result.Failure<IReadOnlyList<ExportTransactionDto>>(
                Error.Validation("Export.RangeTooLarge", $"Export range cannot exceed {maxRangeDays} days"));
        }

        IReadOnlyList<ExportTransactionDto> items = await _repository.GetForExportAsync(
            tenantId,
            request.From,
            request.To,
            request.AccountId,
            request.LedgerId,
            cancellationToken).ConfigureAwait(false);

        return Result.Success(items);
    }
}
