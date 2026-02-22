using Finance.Common.Application.EventBus;
using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Ledgers.IntegrationEvents;

namespace Finance.Modules.Ledgers.Application.Ledgers.CreateLedger;

public sealed class CreateLedgerHandler : ICommandHandler<CreateLedgerCommand, Guid>
{
    private readonly ILedgerRepository _ledgerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEventBus _eventBus;
    private readonly ICurrentTenant _currentTenant;

    public CreateLedgerHandler(
        ILedgerRepository ledgerRepository,
        IUnitOfWork unitOfWork,
        IEventBus eventBus,
        ICurrentTenant currentTenant)
    {
        _ledgerRepository = ledgerRepository;
        _unitOfWork = unitOfWork;
        _eventBus = eventBus;
        _currentTenant = currentTenant;
    }

    public async Task<Result<Guid>> Handle(CreateLedgerCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();
        var ledger = Ledger.Create(tenantId, request.Type, request.Name);

        await _ledgerRepository.AddAsync(ledger, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _eventBus.PublishAsync(
            new LedgerCreatedIntegrationEvent(tenantId, ledger.Id, request.Name),
            cancellationToken);

        return Result.Success(ledger.Id);
    }
}
