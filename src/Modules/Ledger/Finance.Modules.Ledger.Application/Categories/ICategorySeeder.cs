namespace Finance.Modules.Ledger.Application.Categories;

public interface ICategorySeeder
{
    Task EnsureSeededAsync(CancellationToken cancellationToken = default);
}
