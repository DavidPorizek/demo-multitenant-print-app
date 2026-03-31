using System.ComponentModel.DataAnnotations;

namespace PrintApp.Api.Web.Dto;

public sealed class CreateJobRequest
{
    [Range(1, long.MaxValue)]
    public long UserId { get; init; }

    [Range(1, long.MaxValue)]
    public long PrinterId { get; init; }

    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Title { get; init; } = string.Empty;

    [Range(1, 10000)]
    public int Pages { get; init; }
}
