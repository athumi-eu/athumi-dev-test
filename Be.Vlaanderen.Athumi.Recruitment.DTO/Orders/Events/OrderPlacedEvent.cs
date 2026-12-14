using Mediator;

namespace Be.Vlaanderen.Athumi.Recruitment.DTO.Orders.Events;

/// <summary>
/// An order was placed. Published by the Api on RabbitMQ,
/// handled by the Processor.Api. Changes therefore affect both hosts,
/// and messages in the old format that are still in the queue.
/// </summary>
public record OrderPlacedEvent(
    Guid OrderId,
    string CustomerName,
    decimal Total,
    DateTime PlacedAtUtc) : INotification, IFastRequest;
