using Crm.Application.Abstractions;
using Crm.Domain.Crm;
using MediatR;

namespace Crm.Application.Crm;

public sealed record CreateCustomerCommand(string CompanyName, string ContactName, string Email, string LifecycleStage)
    : IRequest<CustomerDto>;

public sealed record CustomerDto(Guid Id, string CompanyName, string ContactName, string Email, string LifecycleStage, int AiLeadScore);

public sealed class CreateCustomerCommandHandler(IApplicationDbContext dbContext, ICurrentTenant currentTenant)
    : IRequestHandler<CreateCustomerCommand, CustomerDto>
{
    public async Task<CustomerDto> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = new Customer(currentTenant.TenantId, request.CompanyName, request.ContactName, request.Email, request.LifecycleStage);

        dbContext.Customers.Add(customer);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new CustomerDto(customer.Id, customer.CompanyName, customer.ContactName, customer.Email, customer.LifecycleStage, customer.AiLeadScore);
    }
}

