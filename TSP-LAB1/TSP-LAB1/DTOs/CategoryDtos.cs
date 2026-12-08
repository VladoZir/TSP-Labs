namespace TSP_LAB1.DTOs;

using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

public sealed record CreateCategoryRequest(
    [Required(AllowEmptyStrings = false)]
    [StringLength(80)]
    string Name,

    [Required(AllowEmptyStrings = false)]
    [StringLength(80)]
    [RegularExpression(@"^[a-z0-9]+(-[a-z0-9]+)*$",
        ErrorMessage = "Slug smije sadržavati samo mala slova, znamenke i crtice između skupina znakova.")]
    string Slug,

    [Range(0, 9999)]
    int SortOrder,

    [Range(1, int.MaxValue)]
    int? ParentCategoryId = null);

public sealed record CategoryResponse(
    int Id,
    string Name,
    string Slug,
    int SortOrder,
    int? ParentCategoryId);