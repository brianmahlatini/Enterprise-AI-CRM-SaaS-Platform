using Crm.Domain.Common;

namespace Crm.Domain.Tenants;

public sealed class Tenant : Entity
{
    private readonly List<TenantMember> _members = [];

    private Tenant()
    {
    }

    public Tenant(string name, string slug, string ownerEmail)
    {
        Name = name.Trim();
        Slug = slug.Trim().ToLowerInvariant();
        OwnerEmail = ownerEmail.Trim().ToLowerInvariant();
    }

    public string Name { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public string OwnerEmail { get; private set; } = string.Empty;
    public string PlanCode { get; private set; } = "trial";
    public string? StripeCustomerId { get; private set; }
    public string? StripeSubscriptionId { get; private set; }
    public TenantSubscriptionStatus SubscriptionStatus { get; private set; } = TenantSubscriptionStatus.Trialing;
    public IReadOnlyCollection<TenantMember> Members => _members;

    public void ActivateSubscription(string customerId, string subscriptionId, string planCode)
    {
        StripeCustomerId = customerId;
        StripeSubscriptionId = subscriptionId;
        PlanCode = planCode;
        SubscriptionStatus = TenantSubscriptionStatus.Active;
        Touch();
    }

    public void MarkPastDue()
    {
        SubscriptionStatus = TenantSubscriptionStatus.PastDue;
        Touch();
    }

    public void CancelSubscription()
    {
        SubscriptionStatus = TenantSubscriptionStatus.Canceled;
        Touch();
    }
}

public enum TenantSubscriptionStatus
{
    Trialing = 0,
    Active = 1,
    PastDue = 2,
    Canceled = 3
}

