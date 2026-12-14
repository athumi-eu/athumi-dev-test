namespace Be.Vlaanderen.Athumi.Recruitment.DTO.Orders.Dto;

/// <summary>
/// An order with its lines.
/// </summary>
public class OrderDto
{
    public Guid Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public DateTime PlacedAtUtc { get; set; }
    public IList<OrderLineDto> Lines { get; set; } = [];
}

/// <summary>
/// One line of an order.
/// </summary>
public class OrderLineDto
{
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}

/// <summary>
/// An order as it appears in the overview.
/// </summary>
public class OrderSummaryDto
{
    public Guid Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public int LineCount { get; set; }
    public DateTime PlacedAtUtc { get; set; }
}
