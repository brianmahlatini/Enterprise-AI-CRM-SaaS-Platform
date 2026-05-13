using Crm.Domain.Common;

namespace Crm.Domain.Crm;

public sealed class Customer : TenantEntity
{
    private Customer()
    {
    }

    public Customer(Guid tenantId, string companyName, string contactName, string email, string lifecycleStage)
        : base(tenantId)
    {
        CompanyName = companyName.Trim();
        ContactName = contactName.Trim();
        Email = email.Trim().ToLowerInvariant();
        LifecycleStage = lifecycleStage.Trim();
    }

    public string CompanyName { get; private set; } = string.Empty;
    public string ContactName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public string LifecycleStage { get; private set; } = "Lead";
    public decimal EstimatedValue { get; private set; }
    public int AiLeadScore { get; private set; }

    public void Score(int score)
    {
        AiLeadScore = Math.Clamp(score, 0, 100);
        Touch();
    }
}

