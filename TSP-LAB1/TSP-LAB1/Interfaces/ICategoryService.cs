using TSP_LAB1.DTOs;
using TSP_LAB1.Models;

namespace TSP_LAB1.Interfaces;

public interface ICategoryService
{
    Task<IReadOnlyList<CategoryProductCount>> GetSummaryAsync(CancellationToken ct);

    Task<CategoryResponse> CreateAsync(CreateCategoryRequest request, CancellationToken ct);
}