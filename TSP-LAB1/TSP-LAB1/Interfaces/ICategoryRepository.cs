using TSP_LAB1.Models;

namespace TSP_LAB1.Interfaces;

public interface ICategoryRepository
{
    Task<IReadOnlyList<CategoryProductCount>> GetProductCountsAsync(CancellationToken ct);

    Task<bool> ExistsAsync(int id, CancellationToken ct);

    Task AddAsync(Category category, CancellationToken ct);
}