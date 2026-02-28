using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Ledgers.CreateLedger;
using Finance.Modules.Ledgers.Domain.Ledgers;
using Finance.Modules.Ledgers.Domain.LedgerPeriods;

namespace Finance.Modules.Ledgers.Application.LedgerPeriods.CloseLedgerPeriod;

public sealed class CloseLedgerPeriodHandler : ICommandHandler<CloseLedgerPeriodCommand>
{
    private readonly ILedgerPeriodRepository _periodRepository;
    private readonly ILedgerRepository _ledgerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly ICurrentUser _currentUser;

    public CloseLedgerPeriodHandler(
        ILedgerPeriodRepository periodRepository,
        ILedgerRepository ledgerRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        ICurrentUser currentUser)
    {
        _periodRepository = periodRepository;
        _ledgerRepository = ledgerRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _currentUser = currentUser;
    }

    public async Task<Result> Handle(CloseLedgerPeriodCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();
        Guid userId = _currentUser.UserId;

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
            period = LedgerPeriod.Create(tenantId, request.LedgerId, request.Year, request.Month);
            await _periodRepository.AddAsync(period, cancellationToken).ConfigureAwait(false);
        }

        try
        {
            period.Close(userId);
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure(Error.Conflict("LedgerPeriod.AlreadyClosed", ex.Message));
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Result.Success();
    }
}
