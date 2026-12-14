using Be.Vlaanderen.Athumi.Recruitment.Common.Results;
using static Be.Vlaanderen.Athumi.Recruitment.Domain.ValidationErrorFactory;

namespace Be.Vlaanderen.Athumi.Recruitment.Domain.Orders;

/// <summary>
/// Data for a new order line, not yet validated.
/// </summary>
public sealed record OrderLineDraft(string? ProductName, int Quantity, decimal UnitPrice);

/// <summary>
/// One line of an order. Belongs to the Order aggregate
/// and is never stored or changed separately from an Order.
/// </summary>
public sealed class OrderLine
{
    public const int ProductNameMaxLength = 200;
    public const int MaxQuantity = 1000;

    private OrderLine()
    {
        // Voor EF Core
    }

    public string ProductName { get; private set; } = null!;

    public int Quantity { get; private set; }

    public Money UnitPrice { get; private set; }

    public Money LineTotal => UnitPrice * Quantity;

    public static Result<OrderLine> Create(OrderLineDraft draft, int index)
    {
        var prefix = $"Lines[{index}]";
        var errors = new List<ErrorMessage>();
        var productName = draft.ProductName?.Trim();

        if (string.IsNullOrEmpty(productName))
        {
            errors.Add(ValidationError("The product name is required.", $"{prefix}.ProductName", draft.ProductName));
        }
        else if (productName.Length > ProductNameMaxLength)
        {
            errors.Add(ValidationError(
                $"The product name can be at most {ProductNameMaxLength} characters long.",
                $"{prefix}.ProductName",
                draft.ProductName));
        }

        if (draft.Quantity is < 1 or > MaxQuantity)
        {
            errors.Add(ValidationError(
                $"The quantity must be between 1 and {MaxQuantity}.",
                $"{prefix}.Quantity",
                draft.Quantity));
        }

        var unitPrice = Money.Create(draft.UnitPrice, $"{prefix}.UnitPrice");
        errors.AddRange(unitPrice.Errors);

        if (unitPrice.IsSuccess && unitPrice.GetDataOrThrowIfInvalid() == Money.Zero)
        {
            errors.Add(ValidationError("The unit price must be greater than 0.", $"{prefix}.UnitPrice", draft.UnitPrice));
        }

        if (errors.Count > 0)
        {
            return Result<OrderLine>.ValidationError(errors);
        }

        return Result<OrderLine>.Ok(new OrderLine
        {
            ProductName = productName!,
            Quantity = draft.Quantity,
            UnitPrice = unitPrice.GetDataOrThrowIfInvalid()
        });
    }
}
