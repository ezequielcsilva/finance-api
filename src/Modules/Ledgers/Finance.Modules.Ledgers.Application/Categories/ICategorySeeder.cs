namespace Finance.Modules.Ledgers.Application.Categories;

public interface ICategorySeeder
{
    Task EnsureSeededAsync(CancellationToken cancellationToken = default);
}
