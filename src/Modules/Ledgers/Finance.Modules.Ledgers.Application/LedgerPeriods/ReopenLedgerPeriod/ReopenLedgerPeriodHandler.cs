using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Ledgers.CreateLedger;
using Finance.Modules.Ledgers.Domain.LedgerPeriods;
using Finance.Modules.Ledgers.Domain.Ledgers;

namespace Finance.Modules.Ledgers.Application.LedgerPeriods.ReopenLedgerPeriod;

public sealed class ReopenLedgerPeriodHandler : ICommandHandler<ReopenLedgerPeriodCommand>
{
    private readonly ILedgerPeriodRepository _periodRepository;
    private readonly ILedgerRepository _ledgerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public ReopenLedgerPeriodHandler(
        ILedgerPeriodRepository periodRepository,
        ILedgerRepository ledgerRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _periodRepository = periodRepository;
        _ledgerRepository = ledgerRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result> Handle(ReopenLedgerPeriodCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        if (request.Year is < 1 or > 9999 || request.Month is < 1 or > 12)
        {
            return Result.Failure(Error.Validation("LedgerPeriod.InvalidPeriod", "Year and month must be valid"));
        }

        Ledger? ledger = await _ledgerRepository.FindByIdAsync(tenantId, request.LedgerId, cancellationToken).ConfigureAwait(false);
        if (ledger is null)
        {
            return Result.Failure(Error.NotFound("Ledger.NotFound", "Ledger not found"));
        }

        LedgerPeriod? period = await _periodRepository.FindAsync(tenantId, request.LedgerId, request.Year, request.Month, cancellationToken).ConfigureAwait(false);
        if (period is null)
        {
            return Result.Failure(Error.NotFound("LedgerPeriod.NotFound", "Period not found or not closed"));
        }

        try
        {
            period.Reopen();
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure(Error.Conflict("LedgerPeriod.NotClosed", ex.Message));
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Result.Success();
    }
}
