namespace TSP_LAB1.Exceptions;

public sealed class ParentCategoryNotFoundException(int parentId)
    : Exception($"Nadređena kategorija s id {parentId} ne postoji.")
{
    public int ParentId { get; } = parentId;
}

public sealed class DuplicateCategorySlugException(string slug)
    : Exception($"Kategorija sa slugom '{slug}' već postoji.")
{
    public string Slug { get; } = slug;
}