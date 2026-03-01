using Finance.Common.Application.Messaging;

namespace Finance.Modules.Tenancy.Application.BusinessEntities.CreateBusinessEntity;

public sealed record CreateBusinessEntityCommand(string Name, string? Document) : ICommand<Guid>;
