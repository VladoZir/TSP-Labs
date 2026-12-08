using Microsoft.EntityFrameworkCore;
using TSP_LAB1.Data;
using TSP_LAB1.Interfaces;
using TSP_LAB1.Models;

namespace TSP_LAB1.Repositories;

public sealed class CategoryRepository(ShopDbContext db) : ICategoryRepository
{
    public async Task<IReadOnlyList<CategoryProductCount>> GetProductCountsAsync(CancellationToken ct)
    {
        return await db.CategoryProductCounts
            .AsNoTracking()
            .OrderBy(x => x.CategoryId)
            .ToListAsync(ct);
    }

    public Task<bool> ExistsAsync(int id, CancellationToken ct)
        => db.Categories.AnyAsync(x => x.Id == id, ct);

    public async Task AddAsync(Category category, CancellationToken ct)
    {
        db.Categories.Add(category);
        await db.SaveChangesAsync(ct);
    }
}