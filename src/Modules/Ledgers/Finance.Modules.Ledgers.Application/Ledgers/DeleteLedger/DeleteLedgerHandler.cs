using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Accounts.CreateAccount;
using Finance.Modules.Ledgers.Application.Ledgers.CreateLedger;
using Finance.Modules.Ledgers.Domain.Ledgers;

namespace Finance.Modules.Ledgers.Application.Ledgers.DeleteLedger;

public sealed class DeleteLedgerHandler : ICommandHandler<DeleteLedgerCommand>
{
    private readonly ILedgerRepository _ledgerRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly ICurrentUser _currentUser;

    public DeleteLedgerHandler(
        ILedgerRepository ledgerRepository,
        IAccountRepository accountRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        ICurrentUser currentUser)
    {
        _ledgerRepository = ledgerRepository;
        _accountRepository = accountRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _currentUser = currentUser;
    }

    public async Task<Result> Handle(DeleteLedgerCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Ledger? ledger = await _ledgerRepository.FindByIdAsync(tenantId, request.LedgerId, cancellationToken).ConfigureAwait(false);
        if (ledger is null)
        {
            return Result.Failure(Error.NotFound("Ledger.NotFound", "Ledger not found"));
        }

        int accountCount = await _accountRepository.CountByLedgerAsync(tenantId, request.LedgerId, cancellationToken).ConfigureAwait(false);
        if (accountCount > 0)
        {
            return Result.Failure(Error.Conflict("Ledger.HasAccounts", "Cannot delete ledger with existing accounts"));
        }

        ledger.PrepareForDeletion(_currentUser.UserId);
        _ledgerRepository.Remove(ledger);
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return Result.Success();
    }
}
