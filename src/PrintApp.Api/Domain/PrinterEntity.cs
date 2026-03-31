namespace PrintApp.Api.Domain;

public sealed class PrinterEntity
{
    public long Id { get; set; }

    public Guid TenantId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;
}
