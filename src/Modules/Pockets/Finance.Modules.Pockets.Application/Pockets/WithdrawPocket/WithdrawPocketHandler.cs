using Finance.Common.Application.EventBus;
using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Pockets.Application.Abstractions.Data;
using Finance.Modules.Pockets.Domain.Pockets;
using Finance.Modules.Pockets.IntegrationEvents;

namespace Finance.Modules.Pockets.Application.Pockets.WithdrawPocket;

public sealed class WithdrawPocketHandler : ICommandHandler<WithdrawPocketCommand, WithdrawPocketResult>
{
    private const string DefaultScope = "pocket_withdraw";

    private readonly IPocketRepository _pocketRepository;
    private readonly IEventBus _eventBus;
    private readonly IIdempotencyKeyStore _idempotencyStore;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public WithdrawPocketHandler(
        IPocketRepository pocketRepository,
        IEventBus eventBus,
        IIdempotencyKeyStore idempotencyStore,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _pocketRepository = pocketRepository;
        _eventBus = eventBus;
        _idempotencyStore = idempotencyStore;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result<WithdrawPocketResult>> Handle(WithdrawPocketCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        if (request.Amount <= 0)
        {
            return Result.Failure<WithdrawPocketResult>(Error.Validation("Pocket.InvalidAmount", "Amount must be greater than zero"));
        }

        string scope = request.IdempotencyScope ?? DefaultScope;
        if (request.IdempotencyKey is not null)
        {
            string? cached = await _idempotencyStore.GetCachedResponseJsonAsync(request.IdempotencyKey, scope, cancellationToken);
            if (cached is not null)
            {
                Guid requestId = System.Text.Json.JsonSerializer.Deserialize<WithdrawPocketResult>(cached)!.RequestId;
                return Result.Success(new WithdrawPocketResult(requestId));
            }
        }

        Pocket? pocket = await _pocketRepository.FindByIdAsync(tenantId, request.PocketId, cancellationToken);
        if (pocket is null)
        {
            return Result.Failure<WithdrawPocketResult>(Error.NotFound("Pocket.NotFound", "Pocket not found"));
        }

        var integrationEvent = new WithdrawRequestedIntegrationEvent(
            tenantId,
            pocket.AccountId,
            request.Amount,
            request.OccurredAtUtc,
            string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            request.IdempotencyKey);

        await _eventBus.PublishAsync(integrationEvent, cancellationToken);

        if (request.IdempotencyKey is not null)
        {
            string responseJson = System.Text.Json.JsonSerializer.Serialize(new WithdrawPocketResult(integrationEvent.Id));
            _idempotencyStore.PrepareAdd(request.IdempotencyKey, scope, responseJson);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new WithdrawPocketResult(integrationEvent.Id));
    }
}
