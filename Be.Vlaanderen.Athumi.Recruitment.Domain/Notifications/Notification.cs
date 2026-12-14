using System.Globalization;
using Be.Vlaanderen.Athumi.Recruitment.Common.Results;
using static Be.Vlaanderen.Athumi.Recruitment.Domain.ValidationErrorFactory;

namespace Be.Vlaanderen.Athumi.Recruitment.Domain.Notifications;

/// <summary>
/// Aggregate root: a notification for the user.
/// </summary>
public sealed class Notification : AggregateRoot
{
    public const int MessageMaxLength = 500;

    private Notification()
    {
        // Voor EF Core
    }

    /// <summary>
    /// Reference to an order: only the id, no navigation to the Order aggregate.
    /// </summary>
    public Guid OrderId { get; private set; }

    public string Message { get; private set; } = null!;

    public DateTime CreatedAtUtc { get; private set; }

    public static Result<Notification> ForPlacedOrder(
        Guid orderId,
        string? customerName,
        decimal orderTotal,
        DateTime createdAtUtc)
    {
        var errors = new List<ErrorMessage>();

        if (orderId == Guid.Empty)
        {
            errors.Add(ValidationError("A notification about an order needs a valid order id.", nameof(OrderId), orderId));
        }

        if (string.IsNullOrWhiteSpace(customerName))
        {
            errors.Add(ValidationError("The customer name is required.", nameof(customerName), customerName));
        }

        if (createdAtUtc.Kind != DateTimeKind.Utc)
        {
            errors.Add(ValidationError("The notification time must be in UTC.", nameof(CreatedAtUtc), createdAtUtc));
        }

        if (errors.Count > 0)
        {
            return Result<Notification>.ValidationError(errors);
        }

        var total = orderTotal.ToString("0.00", CultureInfo.InvariantCulture);
        var message = $"New order from {customerName!.Trim()} for €{total}";

        if (message.Length > MessageMaxLength)
        {
            return Result<Notification>.ValidationError(
                [ValidationError($"A notification can be at most {MessageMaxLength} characters long.", nameof(Message), message)]);
        }

        return Result<Notification>.Ok(new Notification
        {
            Id = Guid.CreateVersion7(),
            OrderId = orderId,
            Message = message,
            CreatedAtUtc = createdAtUtc
        });
    }
}
