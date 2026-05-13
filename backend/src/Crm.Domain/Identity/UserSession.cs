using Crm.Domain.Common;

namespace Crm.Domain.Identity;

public sealed class UserSession : TenantEntity
{
    private UserSession()
    {
    }

    public UserSession(Guid tenantId, Guid userId, string ipAddress, string userAgent)
        : base(tenantId)
    {
        UserId = userId;
        IpAddress = ipAddress;
        UserAgent = userAgent;
        LastSeenAt = DateTimeOffset.UtcNow;
    }

    public Guid UserId { get; private set; }
    public string IpAddress { get; private set; } = string.Empty;
    public string UserAgent { get; private set; } = string.Empty;
    public DateTimeOffset LastSeenAt { get; private set; }
    public DateTimeOffset? EndedAt { get; private set; }
}

