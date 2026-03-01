namespace Finance.Modules.Imports.Application.Imports;

public interface IDedupHashService
{
    string Compute(Guid destinationId, DateTime occurredAtUtc, decimal amount, string descriptionNormalized);
}
