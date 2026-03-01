namespace Finance.Modules.Taxonomy.Application.Categories;

public interface ICategorySeeder
{
    Task EnsureSeededAsync(CancellationToken cancellationToken = default);
}
