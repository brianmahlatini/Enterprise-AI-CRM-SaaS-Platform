using Crm.Domain.Common;

namespace Crm.Domain.Crm;

public sealed class Activity : TenantEntity
{
    private Activity()
    {
    }

    public Activity(Guid tenantId, Guid customerId, string kind, string summary, Guid actorId)
        : base(tenantId)
    {
        CustomerId = customerId;
        Kind = kind.Trim();
        Summary = summary.Trim();
        ActorId = actorId;
    }

    public Guid CustomerId { get; private set; }
    public Guid ActorId { get; private set; }
    public string Kind { get; private set; } = string.Empty;
    public string Summary { get; private set; } = string.Empty;
}

