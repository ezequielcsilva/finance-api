using Finance.Common.Application.Messaging;

namespace Finance.Modules.Taxonomy.Application.Tags.CreateTag;

public sealed record CreateTagCommand(string Name) : ICommand<Guid>;
