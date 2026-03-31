using Microsoft.EntityFrameworkCore;
using PrintApp.Api.Data;

namespace PrintApp.Api.Repository;

public sealed class PrinterRepository(PrintAppDbContext dbContext)
{
    public Task<bool> ExistsForTenantAsync(Guid tenantId, long printerId, CancellationToken cancellationToken)
    {
        return dbContext.Printers.AnyAsync(x => x.TenantId == tenantId && x.Id == printerId, cancellationToken);
    }
}
