namespace PrintApp.Api.Domain;

public sealed class PrintJobEntity
{
    public long Id { get; set; }

    public Guid TenantId { get; set; }

    public long UserId { get; set; }

    public long PrinterId { get; set; }

    public string Title { get; set; } = string.Empty;

    public int Pages { get; set; }

    public JobStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }
}
