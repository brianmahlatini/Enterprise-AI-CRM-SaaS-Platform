using Crm.Application.Abstractions;
using Microsoft.AspNetCore.Http;

namespace Crm.Infrastructure.Tenancy;

public sealed class HeaderCurrentTenant(IHttpContextAccessor httpContextAccessor) : ICurrentTenant
{
    public Guid TenantId
    {
        get
        {
            var http = httpContextAccessor.HttpContext;
            var claimValue = http?.User.FindFirst("tenant_id")?.Value;
            var headerValue = http?.Request.Headers["X-Tenant-Id"].FirstOrDefault();

            if (Guid.TryParse(claimValue ?? headerValue, out var tenantId))
            {
                return tenantId;
            }

            throw new InvalidOperationException("Tenant context is required.");
        }
    }

    public bool HasTenant
    {
        get
        {
            var http = httpContextAccessor.HttpContext;
            return Guid.TryParse(http?.User.FindFirst("tenant_id")?.Value, out _)
                || Guid.TryParse(http?.Request.Headers["X-Tenant-Id"].FirstOrDefault(), out _);
        }
    }
}

