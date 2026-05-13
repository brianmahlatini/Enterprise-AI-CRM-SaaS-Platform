using Crm.Application.Abstractions;
using MediatR;

namespace Crm.Application.Billing;

public sealed record CreateCheckoutCommand(string PlanCode, string SuccessUrl, string CancelUrl) : IRequest<BillingCheckoutResult>;

public sealed class CreateCheckoutCommandHandler(IBillingService billingService, ICurrentTenant currentTenant)
    : IRequestHandler<CreateCheckoutCommand, BillingCheckoutResult>
{
    public Task<BillingCheckoutResult> Handle(CreateCheckoutCommand request, CancellationToken cancellationToken)
    {
        return billingService.CreateSubscriptionCheckoutAsync(currentTenant.TenantId, request.PlanCode, request.SuccessUrl, request.CancelUrl, cancellationToken);
    }
}

