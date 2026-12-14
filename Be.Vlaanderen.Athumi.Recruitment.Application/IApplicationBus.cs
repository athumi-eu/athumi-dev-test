using MassTransit;

namespace Be.Vlaanderen.Athumi.Recruitment.Application;

/// <summary>
/// Publishes messages on RabbitMQ. Handlers use this interface instead of MassTransit itself,
/// so they can be tested without a bus.
/// </summary>
public interface IApplicationBus
{
    Task Publish<T>(T message, CancellationToken cancellationToken) where T : class;
}

internal sealed class ApplicationBus(IPublishEndpoint publishEndpoint) : IApplicationBus
{
    public Task Publish<T>(T message, CancellationToken cancellationToken) where T : class =>
        publishEndpoint.Publish(message, cancellationToken);
}
