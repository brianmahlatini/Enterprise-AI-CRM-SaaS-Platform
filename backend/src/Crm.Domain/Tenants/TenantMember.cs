using Crm.Domain.Common;

namespace Crm.Domain.Tenants;

public sealed class TenantMember : TenantEntity
{
    private TenantMember()
    {
    }

    public TenantMember(Guid tenantId, Guid userId, string role)
        : base(tenantId)
    {
        UserId = userId;
        Role = role;
    }

    public Guid UserId { get; private set; }
    public string Role { get; private set; } = "Member";
}

