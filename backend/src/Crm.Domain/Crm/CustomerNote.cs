using Crm.Domain.Common;

namespace Crm.Domain.Crm;

public sealed class CustomerNote : TenantEntity
{
    private CustomerNote()
    {
    }

    public CustomerNote(Guid tenantId, Guid customerId, Guid authorId, string body)
        : base(tenantId)
    {
        CustomerId = customerId;
        AuthorId = authorId;
        Body = body.Trim();
    }

    public Guid CustomerId { get; private set; }
    public Guid AuthorId { get; private set; }
    public string Body { get; private set; } = string.Empty;
}

