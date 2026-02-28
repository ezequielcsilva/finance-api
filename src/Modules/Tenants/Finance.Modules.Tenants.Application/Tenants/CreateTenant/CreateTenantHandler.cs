using Finance.Common.Application.EventLog;
using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Tenants.Application.Abstractions.Data;
using Finance.Modules.Tenants.Domain;

namespace Finance.Modules.Tenants.Application.Tenants.CreateTenant;

public sealed class CreateTenantHandler : ICommandHandler<CreateTenantCommand, Guid>
{
    private readonly ITenantRepository _tenantRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEventLogWriter _eventLogWriter;
    private readonly ICurrentUser _currentUser;

    public CreateTenantHandler(
        ITenantRepository tenantRepository,
        IUnitOfWork unitOfWork,
        IEventLogWriter eventLogWriter,
        ICurrentUser currentUser)
    {
        _tenantRepository = tenantRepository;
        _unitOfWork = unitOfWork;
        _eventLogWriter = eventLogWriter;
        _currentUser = currentUser;
    }

    public async Task<Result<Guid>> Handle(CreateTenantCommand request, CancellationToken cancellationToken)
    {
        var tenant = Tenant.Create(request.Name);

        await _tenantRepository.AddAsync(tenant, cancellationToken).ConfigureAwait(false);
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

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
        }, cancellationToken).ConfigureAwait(false);

        return Result.Success(tenant.Id);
    }
}
