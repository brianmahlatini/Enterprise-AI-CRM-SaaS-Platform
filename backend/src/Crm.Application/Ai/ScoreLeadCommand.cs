using Crm.Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Crm.Application.Ai;

public sealed record ScoreLeadCommand(Guid CustomerId, string Notes) : IRequest<LeadScoreResult>;

public sealed class ScoreLeadCommandHandler(IApplicationDbContext dbContext, ICurrentTenant currentTenant, IAiAssistant aiAssistant)
    : IRequestHandler<ScoreLeadCommand, LeadScoreResult>
{
    public async Task<LeadScoreResult> Handle(ScoreLeadCommand request, CancellationToken cancellationToken)
    {
        var customer = await dbContext.Customers.SingleAsync(
            x => x.Id == request.CustomerId && x.TenantId == currentTenant.TenantId,
            cancellationToken);

        var result = await aiAssistant.ScoreLeadAsync(
            new LeadScoreRequest(customer.CompanyName, customer.ContactName, customer.Email, 0, request.Notes),
            cancellationToken);

        customer.Score(result.Score);
        await dbContext.SaveChangesAsync(cancellationToken);

        return result;
    }
}

