namespace PrintApp.Api.Domain;

public sealed class TenantEntity
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}
