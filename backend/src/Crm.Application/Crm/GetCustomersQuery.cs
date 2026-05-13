using Crm.Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Crm.Application.Crm;

public sealed record GetCustomersQuery(string? Search) : IRequest<IReadOnlyCollection<CustomerDto>>;

public sealed class GetCustomersQueryHandler(IApplicationDbContext dbContext, ICurrentTenant currentTenant)
    : IRequestHandler<GetCustomersQuery, IReadOnlyCollection<CustomerDto>>
{
    public async Task<IReadOnlyCollection<CustomerDto>> Handle(GetCustomersQuery request, CancellationToken cancellationToken)
    {
        var query = dbContext.Customers
            .AsNoTracking()
            .Where(x => x.TenantId == currentTenant.TenantId);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLowerInvariant();
            query = query.Where(x => x.CompanyName.ToLower().Contains(search) || x.Email.ToLower().Contains(search));
        }

        return await query
            .OrderBy(x => x.CompanyName)
            .Select(x => new CustomerDto(x.Id, x.CompanyName, x.ContactName, x.Email, x.LifecycleStage, x.AiLeadScore))
            .ToListAsync(cancellationToken);
    }
}

