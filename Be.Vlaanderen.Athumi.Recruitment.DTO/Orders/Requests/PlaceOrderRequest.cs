using Be.Vlaanderen.Athumi.Recruitment.Common.Results;
using Be.Vlaanderen.Athumi.Recruitment.DTO.Orders.Dto;
using Mediator;

namespace Be.Vlaanderen.Athumi.Recruitment.DTO.Orders.Requests;

/// <summary>
/// Places a new order.
/// </summary>
public class PlaceOrderRequest : IRequest<Result<OrderDto>>
{
    /// <summary>The customer name (required, at most 100 characters).</summary>
    public string? CustomerName { get; set; }

    /// <summary>The order lines (at least one).</summary>
    public List<PlaceOrderLineRequest>? Lines { get; set; }
}

/// <summary>
/// One line of a new order.
/// </summary>
public class PlaceOrderLineRequest
{
    /// <summary>The product name.</summary>
    public string? ProductName { get; set; }

    /// <summary>The quantity, between 1 and 1000.</summary>
    public int Quantity { get; set; }

    /// <summary>The unit price in euro, at most 2 decimals.</summary>
    public decimal UnitPrice { get; set; }
}
