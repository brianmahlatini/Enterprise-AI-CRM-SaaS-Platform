namespace Crm.Application.Abstractions;

public interface IBillingService
{
    Task<BillingCheckoutResult> CreateSubscriptionCheckoutAsync(Guid tenantId, string planCode, string successUrl, string cancelUrl, CancellationToken cancellationToken);
    Task<BillingPortalResult> CreateBillingPortalAsync(Guid tenantId, string returnUrl, CancellationToken cancellationToken);
}

public sealed record BillingCheckoutResult(string Url);
public sealed record BillingPortalResult(string Url);

