using Be.Vlaanderen.Athumi.Recruitment.DTO.Orders.Events;
using MassTransit;
using Mediator;

namespace Be.Vlaanderen.Athumi.Recruitment.Processor.Api.Orders;

/// <summary>
/// Thin consumer: passes the message on to the handler in the Application layer.
/// A message is only acknowledged once the handler finished without errors.
/// </summary>
public class OrderPlacedEventConsumer(IMediator mediator) : IConsumer<OrderPlacedEvent>
{
    public async Task Consume(ConsumeContext<OrderPlacedEvent> context)
    {
        await mediator.Publish(context.Message, context.CancellationToken);
    }
}
