namespace PrintApp.Api.Domain;

public sealed class UserEntity
{
    public long Id { get; set; }

    public Guid TenantId { get; set; }

    public string Email { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;
}
