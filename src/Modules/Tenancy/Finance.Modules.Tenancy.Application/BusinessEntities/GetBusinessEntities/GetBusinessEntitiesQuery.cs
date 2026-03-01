using Finance.Common.Application.Messaging;

namespace Finance.Modules.Tenancy.Application.BusinessEntities.GetBusinessEntities;

public sealed record GetBusinessEntitiesQuery : IQuery<IReadOnlyList<BusinessEntityDto>>;

public sealed record BusinessEntityDto(
    Guid Id,
    string Name,
    string? Document,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);
