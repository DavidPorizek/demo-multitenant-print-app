using PrintApp.Api.Domain;
using PrintApp.Api.Exception;
using PrintApp.Api.Repository;
using PrintApp.Api.Tenant;
using PrintApp.Api.Web.Dto;

namespace PrintApp.Api.Service;

public sealed class JobService(
    TenantContext tenantContext,
    UserRepository userRepository,
    PrinterRepository printerRepository,
    PrintJobRepository printJobRepository)
{
    public async Task<JobResponse> CreateAsync(CreateJobRequest request, CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId;

        if (!await userRepository.ExistsForTenantAsync(tenantId, request.UserId, cancellationToken))
        {
            throw new BadRequestException("User does not belong to the current tenant.");
        }

        if (!await printerRepository.ExistsForTenantAsync(tenantId, request.PrinterId, cancellationToken))
        {
            throw new BadRequestException("Printer does not belong to the current tenant.");
        }

        var job = new PrintJobEntity
        {
            TenantId = tenantId,
            UserId = request.UserId,
            PrinterId = request.PrinterId,
            Title = request.Title.Trim(),
            Pages = request.Pages,
            Status = JobStatus.Queued,
            CreatedAt = DateTime.UtcNow
        };


        await printJobRepository.AddAsync(job, cancellationToken);
        await printJobRepository.SaveChangesAsync(cancellationToken);

        _ = Task.Run(async () => await RenderPreviewAsync(job.Id));

        return Map(job);
    }

    private async Task RenderPreviewAsync(long jobId)
    {
        await Task.Delay(2000);

        var tenantId = tenantContext.TenantId;

        Console.WriteLine($"Starting preview rendering for job {jobId} in tenant {tenantId}");

        var executableName = "PreviewRenderer".AppendExecutableExtension();
        var executablePath = "renderers\\" + executableName;

        var process = new System.Diagnostics.Process
        {
            StartInfo = new System.Diagnostics.ProcessStartInfo
            {
                FileName = executablePath,
                Arguments = $"--tenantId {tenantId} --jobId {jobId}",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            }
        };

        process.Start();
        await process.WaitForExitAsync().ConfigureAwait(true);

        Console.WriteLine($"Finished preview rendering for job {jobId} in tenant {tenantId}");
    }

    private static string AppendExecutableExtension(this string fileName)
    {
        if (OperatingSystem.IsWindows())
        {
            return fileName + ".exe";
        }
        else if (OperatingSystem.IsLinux())
        {
            return fileName;
        }
        else
        {
            return fileName + ".exe";
        }
    }

    public async Task<PagedResponse<JobResponse>> ListAsync(
        JobStatus? status,
        long? userId,
        long? printerId,
        int page,
        int size,
        CancellationToken cancellationToken)
    {
        if (page < 0)
        {
            throw new BadRequestException("Page must be greater than or equal to 0.");
        }

        if (size <= 0 || size > 100)
        {
            throw new BadRequestException("Size must be between 1 and 100.");
        }

        var query = new JobListQuery(status, userId, printerId, page, size);
        var tenantId = tenantContext.TenantId;
        var totalElements = await printJobRepository.CountAsync(tenantId, query, cancellationToken);
        var jobs = await printJobRepository.ListAsync(tenantId, query, cancellationToken);

        return new PagedResponse<JobResponse>
        {
            Content = jobs.Select(Map).ToList(),
            TotalElements = totalElements,
            TotalPages = totalElements == 0 ? 0 : (int)Math.Ceiling(totalElements / (double)size),
            Size = size,
            Number = page
        };
    }

    public async Task<JobResponse> GetByIdAsync(long id, CancellationToken cancellationToken)
    {
        var job = await printJobRepository.GetByIdAsync(tenantContext.TenantId, id, cancellationToken);
        if (job is null)
        {
            throw new ResourceNotFoundException("Print job was not found.");
        }

        return Map(job);
    }

    private static JobResponse Map(PrintJobEntity job)
    {
        return new JobResponse
        {
            Id = job.Id,
            UserId = job.UserId,
            PrinterId = job.PrinterId,
            Title = job.Title,
            Pages = job.Pages,
            Status = job.Status,
            CreatedAt = job.CreatedAt
        };
    }
}
