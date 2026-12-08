using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TSP_LAB1.DTOs;
using TSP_LAB1.Interfaces;

namespace TSP_LAB1.Controllers;

[ApiController]
[Route("api/categories")]
public sealed class CategoriesController(ICategoryService categoryService) : ControllerBase
{
    [HttpGet("summary")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetSummary(CancellationToken ct)
    {
        var summary = await categoryService.GetSummaryAsync(ct);
        return Ok(summary);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CategoryResponse>> Create(
        CreateCategoryRequest request, CancellationToken ct)
    {
        var result = await categoryService.CreateAsync(request, ct);
        return Created($"/api/categories/{result.Id}", result);
    }
}