using Microsoft.EntityFrameworkCore;
using Npgsql;
using TSP_LAB1.DTOs;
using TSP_LAB1.Exceptions;
using TSP_LAB1.Interfaces;
using TSP_LAB1.Models;

namespace TSP_LAB1.Services;

public sealed class CategoryService(ICategoryRepository repository) : ICategoryService
{
    public Task<IReadOnlyList<CategoryProductCount>> GetSummaryAsync(CancellationToken ct)
        => repository.GetProductCountsAsync(ct);

    public async Task<CategoryResponse> CreateAsync(CreateCategoryRequest request, CancellationToken ct)
    {
        
        if (request.ParentCategoryId is { } parentId &&
            !await repository.ExistsAsync(parentId, ct))
        {
            throw new ParentCategoryNotFoundException(parentId);
        }

        var category = new Category
        {
            Name = request.Name,
            Slug = request.Slug,
            SortOrder = request.SortOrder,
            ParentCategoryId = request.ParentCategoryId
        };

        try
        {
            await repository.AddAsync(category, ct);
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation,
                ConstraintName: "IX_Categories_Slug"
            })
        {
            throw new DuplicateCategorySlugException(request.Slug);
        }

        return new CategoryResponse(
            category.Id,
            category.Name,
            category.Slug,
            category.SortOrder,
            category.ParentCategoryId);
    }
}