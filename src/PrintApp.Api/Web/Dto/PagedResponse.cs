namespace PrintApp.Api.Web.Dto;

public sealed class PagedResponse<T>
{
    public required IReadOnlyList<T> Content { get; init; }

    public int TotalElements { get; init; }

    public int TotalPages { get; init; }

    public int Size { get; init; }

    public int Number { get; init; }
}
