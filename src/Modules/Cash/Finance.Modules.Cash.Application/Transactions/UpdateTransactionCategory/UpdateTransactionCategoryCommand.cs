using Finance.Common.Application.Messaging;

namespace Finance.Modules.Cash.Application.Transactions.UpdateTransactionCategory;

public sealed record UpdateTransactionCategoryCommand(Guid Id, Guid? CategoryId) : ICommand;
