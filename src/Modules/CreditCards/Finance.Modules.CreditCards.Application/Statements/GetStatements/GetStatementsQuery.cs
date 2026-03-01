using Finance.Common.Application.Messaging;

namespace Finance.Modules.CreditCards.Application.Statements.GetStatements;

public sealed record GetStatementsQuery(Guid CardId) : IQuery<IReadOnlyList<StatementWithChargesDto>>;
