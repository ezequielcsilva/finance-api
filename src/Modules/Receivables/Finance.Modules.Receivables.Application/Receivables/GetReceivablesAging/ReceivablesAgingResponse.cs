namespace Finance.Modules.Receivables.Application.Receivables.GetReceivablesAging;

public sealed record ReceivablesAgingResponse(
    DateOnly AsOf,
    decimal Bucket0To30,
    decimal Bucket31To60,
    decimal Bucket61To90,
    decimal BucketOver90,
    decimal Total);
