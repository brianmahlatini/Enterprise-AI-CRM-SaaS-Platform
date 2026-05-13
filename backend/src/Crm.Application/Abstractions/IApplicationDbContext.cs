using Crm.Domain.Crm;
using Crm.Domain.Identity;
using Crm.Domain.Tenants;
using Microsoft.EntityFrameworkCore;

namespace Crm.Application.Abstractions;

public interface IApplicationDbContext
{
    DbSet<Tenant> Tenants { get; }
    DbSet<TenantMember> TenantMembers { get; }
    DbSet<AppUser> Users { get; }
    DbSet<RefreshToken> RefreshTokens { get; }
    DbSet<UserSession> UserSessions { get; }
    DbSet<Customer> Customers { get; }
    DbSet<Opportunity> Opportunities { get; }
    DbSet<Activity> Activities { get; }
    DbSet<Notification> Notifications { get; }
    DbSet<CustomerNote> CustomerNotes { get; }
    DbSet<TeamMessage> TeamMessages { get; }
    DbSet<CompanyDocument> CompanyDocuments { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
