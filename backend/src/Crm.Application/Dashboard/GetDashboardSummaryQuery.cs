using Crm.Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Crm.Application.Dashboard;

public sealed record GetDashboardSummaryQuery : IRequest<DashboardSummaryDto>;

public sealed record DashboardSummaryDto(int CustomerCount, int QualifiedLeadCount, decimal PipelineValue, int UnreadNotifications);

public sealed class GetDashboardSummaryQueryHandler(
    IApplicationDbContext dbContext,
    ICurrentTenant currentTenant,
    IDashboardCache dashboardCache)
    : IRequestHandler<GetDashboardSummaryQuery, DashboardSummaryDto>
{
    public async Task<DashboardSummaryDto> Handle(GetDashboardSummaryQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = $"tenant:{currentTenant.TenantId}:dashboard";
        var cached = await dashboardCache.GetAsync<DashboardSummaryDto>(cacheKey, cancellationToken);
        if (cached is not null)
        {
            return cached;
        }

        var summary = new DashboardSummaryDto(
            await dbContext.Customers.CountAsync(x => x.TenantId == currentTenant.TenantId, cancellationToken),
            await dbContext.Customers.CountAsync(x => x.TenantId == currentTenant.TenantId && x.AiLeadScore >= 70, cancellationToken),
            await dbContext.Opportunities.Where(x => x.TenantId == currentTenant.TenantId).SumAsync(x => x.Amount, cancellationToken),
            await dbContext.Notifications.CountAsync(x => x.TenantId == currentTenant.TenantId && !x.IsRead, cancellationToken));

        await dashboardCache.SetAsync(cacheKey, summary, TimeSpan.FromMinutes(5), cancellationToken);
        return summary;
    }
}

