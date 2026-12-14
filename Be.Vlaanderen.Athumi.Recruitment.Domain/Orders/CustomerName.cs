using Be.Vlaanderen.Athumi.Recruitment.Common.Results;
using static Be.Vlaanderen.Athumi.Recruitment.Domain.ValidationErrorFactory;

namespace Be.Vlaanderen.Athumi.Recruitment.Domain.Orders;

/// <summary>
/// Value object for the customer name.
/// </summary>
public sealed record CustomerName
{
    public const int MaxLength = 100;

    private CustomerName(string value) => Value = value;

    public string Value { get; }

    public static Result<CustomerName> Create(string? value)
    {
        var trimmed = value?.Trim();

        if (string.IsNullOrEmpty(trimmed))
        {
            return Result<CustomerName>.ValidationError(
                [ValidationError("The customer name is required.", nameof(CustomerName), value)]);
        }

        if (trimmed.Length > MaxLength)
        {
            return Result<CustomerName>.ValidationError(
                [ValidationError($"The customer name can be at most {MaxLength} characters long.", nameof(CustomerName), value)]);
        }

        return Result<CustomerName>.Ok(new CustomerName(trimmed));
    }

    /// <summary>
    /// Only for reading back a name that was already validated and stored.
    /// </summary>
    public static CustomerName Rehydrate(string value) => new(value);

    public override string ToString() => Value;
}
