using Be.Vlaanderen.Athumi.Recruitment.Common.Results;
using static Be.Vlaanderen.Athumi.Recruitment.Domain.ValidationErrorFactory;

namespace Be.Vlaanderen.Athumi.Recruitment.Domain.Orders;

/// <summary>
/// Aggregate root for an order. All rules about a valid order
/// live here, not in the controller, the handler or the database.
/// </summary>
public sealed class Order : AggregateRoot
{
    public const int MaxLines = 50;

    private readonly List<OrderLine> _lines = [];

    private Order()
    {
        // Voor EF Core
    }

    public CustomerName CustomerName { get; private set; } = null!;

    public DateTime PlacedAtUtc { get; private set; }

    public IReadOnlyList<OrderLine> Lines => _lines.AsReadOnly();

    public Money Total => _lines.Aggregate(Money.Zero, (total, line) => total + line.LineTotal);

    /// <summary>
    /// Places a new order. Returns all validation errors at once,
    /// so the user can fix them in one go.
    /// </summary>
    public static Result<Order> Place(
        Guid id,
        string? customerName,
        IReadOnlyCollection<OrderLineDraft>? lines,
        DateTime placedAtUtc)
    {
        var errors = new List<ErrorMessage>();

        if (id == Guid.Empty)
        {
            errors.Add(ValidationError("An order needs a valid id.", nameof(Id), id));
        }

        if (placedAtUtc.Kind != DateTimeKind.Utc)
        {
            errors.Add(ValidationError("The order time must be in UTC.", nameof(PlacedAtUtc), placedAtUtc));
        }

        var name = CustomerName.Create(customerName);
        errors.AddRange(name.Errors);

        var drafts = lines ?? [];
        if (drafts.Count == 0)
        {
            errors.Add(ValidationError("An order must contain at least one line.", nameof(Lines), null));
        }
        else if (drafts.Count > MaxLines)
        {
            errors.Add(ValidationError($"An order can contain at most {MaxLines} lines.", nameof(Lines), drafts.Count));
        }

        var orderLines = new List<OrderLine>();
        var index = 0;
        foreach (var draft in drafts)
        {
            var line = OrderLine.Create(draft, index++);
            if (line.IsSuccess)
            {
                orderLines.Add(line.GetDataOrThrowIfInvalid());
            }
            else
            {
                errors.AddRange(line.Errors);
            }
        }

        if (errors.Count > 0)
        {
            return Result<Order>.ValidationError(errors);
        }

        var order = new Order
        {
            Id = id,
            CustomerName = name.GetDataOrThrowIfInvalid(),
            PlacedAtUtc = placedAtUtc
        };
        order._lines.AddRange(orderLines);

        order.Raise(new OrderPlacedDomainEvent(order.Id, order.CustomerName.Value, order.Total.Amount, order.PlacedAtUtc));

        return Result<Order>.Ok(order);
    }
}
