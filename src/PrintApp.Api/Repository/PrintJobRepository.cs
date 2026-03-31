using Microsoft.EntityFrameworkCore;
using PrintApp.Api.Data;
using PrintApp.Api.Domain;

namespace PrintApp.Api.Repository;

public sealed class PrintJobRepository(PrintAppDbContext dbContext)
{
    public async Task AddAsync(PrintJobEntity job, CancellationToken cancellationToken)
    {
        await dbContext.PrintJobs.AddAsync(job, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<PrintJobEntity?> GetByIdAsync(Guid tenantId, long jobId, CancellationToken cancellationToken)
    {
        return dbContext.PrintJobs
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.TenantId == tenantId && x.Id == jobId, cancellationToken);
    }

    public Task<int> CountAsync(Guid tenantId, JobListQuery query, CancellationToken cancellationToken)
    {
        return BuildQuery(tenantId, query).CountAsync(cancellationToken);
    }

    public Task<List<PrintJobEntity>> ListAsync(Guid tenantId, JobListQuery query, CancellationToken cancellationToken)
    {
        return BuildQuery(tenantId, query)
            .OrderByDescending(x => x.CreatedAt)
            .Skip(query.Page * query.Size)
            .Take(query.Size)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    private IQueryable<PrintJobEntity> BuildQuery(Guid tenantId, JobListQuery query)
    {
        var jobs = dbContext.PrintJobs.Where(x => x.TenantId == tenantId);

        if (query.Status.HasValue)
        {
            jobs = jobs.Where(x => x.Status == query.Status.Value);
        }

        if (query.UserId.HasValue)
        {
            jobs = jobs.Where(x => x.UserId == query.UserId.Value);
        }

        if (query.PrinterId.HasValue)
        {
            jobs = jobs.Where(x => x.PrinterId == query.PrinterId.Value);
        }

        return jobs;
    }
}
