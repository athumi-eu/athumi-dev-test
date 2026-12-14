using Be.Vlaanderen.Athumi.Recruitment.Domain.Orders;
using Be.Vlaanderen.Athumi.Recruitment.DTO.Orders.Dto;

namespace Be.Vlaanderen.Athumi.Recruitment.Application.Orders;

public static class OrderMapping
{
    public static OrderDto ToDto(this Order order) => new()
    {
        Id = order.Id,
        CustomerName = order.CustomerName.Value,
        Total = order.Total.Amount,
        PlacedAtUtc = order.PlacedAtUtc,
        Lines = order.Lines
            .Select(line => new OrderLineDto
            {
                ProductName = line.ProductName,
                Quantity = line.Quantity,
                UnitPrice = line.UnitPrice.Amount,
                LineTotal = line.LineTotal.Amount
            })
            .ToList()
    };

    public static OrderSummaryDto ToSummaryDto(this Order order) => new()
    {
        Id = order.Id,
        CustomerName = order.CustomerName.Value,
        Total = order.Total.Amount,
        LineCount = order.Lines.Count,
        PlacedAtUtc = order.PlacedAtUtc
    };
}
