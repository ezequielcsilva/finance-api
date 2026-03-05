using Finance.Common.Application.Messaging;
using Finance.Modules.Pockets.Application.Pockets.GetPockets;

namespace Finance.Modules.Pockets.Application.Pockets.GetPocket;

public sealed record GetPocketQuery(Guid PocketId) : IQuery<PocketDto?>;
