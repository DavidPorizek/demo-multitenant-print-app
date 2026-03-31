using System.Threading;

namespace PrintApp.Api.Tenant;

public sealed class TenantContext
{
    private static readonly AsyncLocal<Guid?> CurrentTenantId = new();

    public Guid TenantId => CurrentTenantId.Value ?? throw new InvalidOperationException("Tenant context is not available.");

    public void SetTenantId(Guid tenantId)
    {
        CurrentTenantId.Value = tenantId;
    }

    public void Clear()
    {
        CurrentTenantId.Value = null;
    }
}
