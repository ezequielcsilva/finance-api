using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Infrastructure.Tenancy;
using Finance.Modules.Ledger.Application.Abstractions.Data;
using Finance.Modules.Ledger.Domain;

namespace Finance.Modules.Ledger.Application.Ledgers.CreateLedger;

public sealed class CreateLedgerHandler : ICommandHandler<CreateLedgerCommand, Guid>
{
    private readonly ILedgerRepository _ledgerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public CreateLedgerHandler(ILedgerRepository ledgerRepository, IUnitOfWork unitOfWork, ICurrentTenant currentTenant)
    {
        _ledgerRepository = ledgerRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result<Guid>> Handle(CreateLedgerCommand request, CancellationToken cancellationToken)
    {
        var tenantId = _currentTenant.GetRequiredTenantId();
        var ledger = Ledger.Create(tenantId, request.Type, request.Name);

        await _ledgerRepository.AddAsync(ledger, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(ledger.Id);
    }
}
