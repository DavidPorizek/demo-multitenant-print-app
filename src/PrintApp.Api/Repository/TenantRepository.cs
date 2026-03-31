using Microsoft.EntityFrameworkCore;
using PrintApp.Api.Data;

namespace PrintApp.Api.Repository;

public sealed class TenantRepository(PrintAppDbContext dbContext)
{
    public Task<bool> ExistsAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        return dbContext.Tenants.AnyAsync(x => x.Id == tenantId, cancellationToken);
    }
}
