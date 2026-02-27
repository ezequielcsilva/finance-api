namespace Finance.Modules.Ledgers.Application.Goals.ReserveTransfers;

public sealed record CreateGoalReserveTransferResponse(
    Guid TransferGroupId,
    Guid FromTransactionId,
    Guid ToTransactionId);
