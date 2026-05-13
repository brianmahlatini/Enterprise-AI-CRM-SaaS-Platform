using Crm.Domain.Common;

namespace Crm.Domain.Crm;

public sealed class Opportunity : TenantEntity
{
    private Opportunity()
    {
    }

    public Opportunity(Guid tenantId, Guid customerId, string title, decimal amount, string stage)
        : base(tenantId)
    {
        CustomerId = customerId;
        Title = title.Trim();
        Amount = amount;
        Stage = stage.Trim();
    }

    public Guid CustomerId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public decimal Amount { get; private set; }
    public string Stage { get; private set; } = "Qualified";
    public DateOnly? ExpectedCloseDate { get; private set; }
}

