using Crm.Application.Abstractions;
using Crm.Domain.Crm;
using MediatR;

namespace Crm.Application.Crm;

public sealed record CreateCustomerNoteCommand(Guid CustomerId, string Body) : IRequest<CustomerNoteDto>;

public sealed record CustomerNoteDto(Guid Id, Guid CustomerId, string Body, DateTimeOffset CreatedAt);

public sealed class CreateCustomerNoteCommandHandler(
    IApplicationDbContext dbContext,
    ICurrentTenant currentTenant,
    ICurrentUser currentUser)
    : IRequestHandler<CreateCustomerNoteCommand, CustomerNoteDto>
{
    public async Task<CustomerNoteDto> Handle(CreateCustomerNoteCommand request, CancellationToken cancellationToken)
    {
        var note = new CustomerNote(currentTenant.TenantId, request.CustomerId, currentUser.UserId, request.Body);

        dbContext.CustomerNotes.Add(note);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new CustomerNoteDto(note.Id, note.CustomerId, note.Body, note.CreatedAt);
    }
}
