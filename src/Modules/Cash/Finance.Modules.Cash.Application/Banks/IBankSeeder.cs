namespace Finance.Modules.Cash.Application.Banks;

public interface IBankSeeder
{
    Task EnsureSeededAsync(CancellationToken cancellationToken = default);
}
