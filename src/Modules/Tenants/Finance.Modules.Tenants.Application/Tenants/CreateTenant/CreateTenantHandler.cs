using Finance.Common.Application.EventBus;
using Finance.Common.Application.EventLog;
using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Tenants.Application.Abstractions.Data;
using Finance.Modules.Tenants.Domain;
using Finance.Modules.Tenants.IntegrationEvents;

namespace Finance.Modules.Tenants.Application.Tenants.CreateTenant;

public sealed class CreateTenantHandler : ICommandHandler<CreateTenantCommand, Guid>
{
    private readonly ITenantRepository _tenantRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEventLogWriter _eventLogWriter;
    private readonly IEventBus _eventBus;
    private readonly ICurrentUser _currentUser;

    public CreateTenantHandler(
        ITenantRepository tenantRepository,
        IUnitOfWork unitOfWork,
        IEventLogWriter eventLogWriter,
        IEventBus eventBus,
        ICurrentUser currentUser)
    {
        _tenantRepository = tenantRepository;
        _unitOfWork = unitOfWork;
        _eventLogWriter = eventLogWriter;
        _eventBus = eventBus;
        _currentUser = currentUser;
    }

    public async Task<Result<Guid>> Handle(CreateTenantCommand request, CancellationToken cancellationToken)
    {
        var tenant = Tenant.Create(request.Name);

        await _tenantRepository.AddAsync(tenant, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _eventBus.PublishAsync(new TenantCreatedIntegrationEvent(tenant.Id, tenant.Name), cancellationToken);

        await _eventLogWriter.AppendAsync(new EventLogEntry
        {
            TenantId = tenant.Id,
            OccurredAtUtc = DateTimeOffset.UtcNow,
            EventType = "tenancy.tenant.created",
            AggregateType = "Tenant",
            AggregateId = tenant.Id,
            ActorUserId = _currentUser.UserId.ToString(),
            Severity = "Info",
            Data = new { tenantId = tenant.Id, name = request.Name }
        }, cancellationToken);

        return Result.Success(tenant.Id);
    }
}
