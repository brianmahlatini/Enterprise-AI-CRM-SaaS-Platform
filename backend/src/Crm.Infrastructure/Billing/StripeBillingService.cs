using Crm.Application.Abstractions;
using Crm.Domain.Tenants;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Stripe;
using Stripe.Checkout;

namespace Crm.Infrastructure.Billing;

public sealed class StripeBillingService(IApplicationDbContext dbContext, IOptions<StripeBillingOptions> options) : IBillingService
{
    public async Task<BillingCheckoutResult> CreateSubscriptionCheckoutAsync(Guid tenantId, string planCode, string successUrl, string cancelUrl, CancellationToken cancellationToken)
    {
        var tenant = await dbContext.Tenants.SingleAsync(x => x.Id == tenantId, cancellationToken);
        var priceId = planCode.Equals("annual", StringComparison.OrdinalIgnoreCase)
            ? options.Value.AnnualPriceId
            : options.Value.MonthlyPriceId;

        var service = new SessionService();
        var session = await service.CreateAsync(new SessionCreateOptions
        {
            Mode = "subscription",
            SuccessUrl = successUrl,
            CancelUrl = cancelUrl,
            CustomerEmail = tenant.OwnerEmail,
            ClientReferenceId = tenant.Id.ToString(),
            Metadata = new Dictionary<string, string>
            {
                ["tenantId"] = tenant.Id.ToString(),
                ["planCode"] = planCode
            },
            LineItems =
            [
                new SessionLineItemOptions
                {
                    Price = priceId,
                    Quantity = 1
                }
            ]
        }, cancellationToken: cancellationToken);

        return new BillingCheckoutResult(session.Url);
    }

    public async Task<BillingPortalResult> CreateBillingPortalAsync(Guid tenantId, string returnUrl, CancellationToken cancellationToken)
    {
        var tenant = await dbContext.Tenants.SingleAsync(x => x.Id == tenantId, cancellationToken);
        if (string.IsNullOrWhiteSpace(tenant.StripeCustomerId))
        {
            throw new InvalidOperationException("Tenant does not have a Stripe customer yet.");
        }

        var service = new Stripe.BillingPortal.SessionService();
        var session = await service.CreateAsync(new Stripe.BillingPortal.SessionCreateOptions
        {
            Customer = tenant.StripeCustomerId,
            ReturnUrl = returnUrl
        }, cancellationToken: cancellationToken);

        return new BillingPortalResult(session.Url);
    }
}

