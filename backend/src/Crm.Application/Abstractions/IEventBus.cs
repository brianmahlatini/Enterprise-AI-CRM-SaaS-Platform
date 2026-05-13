namespace Crm.Application.Abstractions;

public interface IEventBus
{
    Task PublishAsync<TMessage>(string queue, TMessage message, CancellationToken cancellationToken);
}

