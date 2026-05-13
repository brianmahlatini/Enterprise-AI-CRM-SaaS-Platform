using Crm.Domain.Common;

namespace Crm.Domain.Crm;

public sealed class TeamMessage : TenantEntity
{
    private TeamMessage()
    {
    }

    public TeamMessage(Guid tenantId, Guid senderId, string channel, string body)
        : base(tenantId)
    {
        SenderId = senderId;
        Channel = channel.Trim().ToLowerInvariant();
        Body = body.Trim();
    }

    public Guid SenderId { get; private set; }
    public string Channel { get; private set; } = "general";
    public string Body { get; private set; } = string.Empty;
}

