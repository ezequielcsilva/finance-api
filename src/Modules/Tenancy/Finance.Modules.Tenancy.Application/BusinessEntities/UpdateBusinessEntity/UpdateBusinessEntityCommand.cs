using Finance.Common.Application.Messaging;

namespace Finance.Modules.Tenancy.Application.BusinessEntities.UpdateBusinessEntity;

public sealed record UpdateBusinessEntityCommand(
    Guid Id,
    string? Name,
    string? Document,
    bool? IsActive) : ICommand;
