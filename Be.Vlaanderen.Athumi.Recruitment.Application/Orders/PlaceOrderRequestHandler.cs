using Be.Vlaanderen.Athumi.Recruitment.Domain.Orders;
using Be.Vlaanderen.Athumi.Recruitment.DTO.Orders.Dto;
using Be.Vlaanderen.Athumi.Recruitment.DTO.Orders.Events;
using Be.Vlaanderen.Athumi.Recruitment.DTO.Orders.Requests;

namespace Be.Vlaanderen.Athumi.Recruitment.Application.Orders;

public class PlaceOrderRequestHandler(
    IRecruitmentUnitOfWork unitOfWork,
    IApplicationBus applicationBus,
    TimeProvider timeProvider) : IRequestHandler<PlaceOrderRequest, Result<OrderDto>>
{
    public async ValueTask<Result<OrderDto>> Handle(PlaceOrderRequest request, CancellationToken cancellationToken)
    {
        var drafts = (request.Lines ?? [])
            .Select(line => new OrderLineDraft(line.ProductName, line.Quantity, line.UnitPrice))
            .ToList();

        var placed = Order.Place(
            Guid.CreateVersion7(),
            request.CustomerName,
            drafts,
            timeProvider.GetUtcNow().UtcDateTime);

        if (!placed.IsSuccess)
        {
            return Result<OrderDto>.ValidationError(placed.Errors);
        }

        var order = placed.GetDataOrThrowIfInvalid();

        await unitOfWork.Orders.Add(order, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        // Translate domain events into messages for the Processor.Api.
        foreach (var domainEvent in order.DequeueDomainEvents())
        {
            if (domainEvent is OrderPlacedDomainEvent orderPlaced)
            {
                await applicationBus.Publish(
                    new OrderPlacedEvent(
                        orderPlaced.OrderId,
                        orderPlaced.CustomerName,
                        orderPlaced.Total,
                        orderPlaced.PlacedAtUtc),
                    cancellationToken);
            }
        }

        return Result<OrderDto>.Ok(order.ToDto());
    }
}
