using Crm.Application.Abstractions;
using Crm.Domain.Crm;
using MediatR;

namespace Crm.Application.Collaboration;

public sealed record SendTeamMessageCommand(string Channel, string Body) : IRequest<TeamMessageDto>;

public sealed record TeamMessageDto(Guid Id, string Channel, string Body, DateTimeOffset CreatedAt);

public sealed class SendTeamMessageCommandHandler(
    IApplicationDbContext dbContext,
    ICurrentTenant currentTenant,
    ICurrentUser currentUser,
    IEventBus eventBus)
    : IRequestHandler<SendTeamMessageCommand, TeamMessageDto>
{
    public async Task<TeamMessageDto> Handle(SendTeamMessageCommand request, CancellationToken cancellationToken)
    {
        var message = new TeamMessage(currentTenant.TenantId, currentUser.UserId, request.Channel, request.Body);

        dbContext.TeamMessages.Add(message);
        await dbContext.SaveChangesAsync(cancellationToken);
        await eventBus.PublishAsync("notification-queue", new { currentTenant.TenantId, message.Channel, message.Body }, cancellationToken);

        return new TeamMessageDto(message.Id, message.Channel, message.Body, message.CreatedAt);
    }
}
