using PrintApp.Api.Exception;
using PrintApp.Api.Repository;

namespace PrintApp.Api.Tenant;

public sealed class TenantMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, TenantContext tenantContext, TenantRepository tenantRepository)
    {
        if (!context.Request.Path.StartsWithSegments("/api"))
        {
            await next(context);
            return;
        }

        var headerValue = context.Request.Headers["X-Tenant-Id"].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(headerValue))
        {
            throw new BadRequestException("Missing required X-Tenant-Id header.");
        }

        if (!Guid.TryParse(headerValue, out var tenantId))
        {
            throw new BadRequestException("X-Tenant-Id must be a valid UUID.");
        }

        if (!await tenantRepository.ExistsAsync(tenantId, context.RequestAborted))
        {
            throw new BadRequestException("Unknown tenant.");
        }

        tenantContext.SetTenantId(tenantId);

        try
        {
            await next(context);
        }
        finally
        {
            tenantContext.Clear();
        }
    }
}
