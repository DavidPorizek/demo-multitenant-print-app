using Microsoft.EntityFrameworkCore;
using PrintApp.Api.Data;

namespace PrintApp.Api.Repository;

public sealed class UserRepository(PrintAppDbContext dbContext)
{
    public Task<bool> ExistsForTenantAsync(Guid tenantId, long userId, CancellationToken cancellationToken)
    {
        return dbContext.Users.AnyAsync(x => x.TenantId == tenantId && x.Id == userId, cancellationToken);
    }
}
