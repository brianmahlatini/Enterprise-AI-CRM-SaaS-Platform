using Crm.Domain.Common;

namespace Crm.Domain.Crm;

public sealed class Notification : TenantEntity
{
    private Notification()
    {
    }

    public Notification(Guid tenantId, Guid userId, string title, string body)
        : base(tenantId)
    {
        UserId = userId;
        Title = title.Trim();
        Body = body.Trim();
    }

    public Guid UserId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Body { get; private set; } = string.Empty;
    public bool IsRead { get; private set; }
}

