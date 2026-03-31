using PrintApp.Api.Domain;

namespace PrintApp.Api.Web.Dto;

public sealed class JobResponse
{
    public long Id { get; init; }

    public long UserId { get; init; }

    public long PrinterId { get; init; }

    public string Title { get; init; } = string.Empty;

    public int Pages { get; init; }

    public JobStatus Status { get; init; }

    public DateTime CreatedAt { get; init; }
}
