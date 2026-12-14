using System.Globalization;
using Be.Vlaanderen.Athumi.Recruitment.Common.Results;
using static Be.Vlaanderen.Athumi.Recruitment.Domain.ValidationErrorFactory;

namespace Be.Vlaanderen.Athumi.Recruitment.Domain.Orders;

/// <summary>
/// Value object for an amount in euro: never negative, at most 2 decimals.
/// </summary>
public readonly record struct Money
{
    private Money(decimal amount) => Amount = amount;

    public decimal Amount { get; }

    public static Money Zero => new(0m);

    public static Result<Money> Create(decimal amount, string property = nameof(Money))
    {
        if (amount < 0)
        {
            return Result<Money>.ValidationError([ValidationError("An amount cannot be negative.", property, amount)]);
        }

        if (decimal.Round(amount, 2) != amount)
        {
            return Result<Money>.ValidationError([ValidationError("An amount can have at most 2 decimals.", property, amount)]);
        }

        return Result<Money>.Ok(new Money(amount));
    }

    /// <summary>
    /// Only for reading back an amount that was already validated and stored.
    /// </summary>
    public static Money Rehydrate(decimal amount) => new(amount);

    public static Money operator +(Money left, Money right) => new(left.Amount + right.Amount);

    public static Money operator *(Money money, int quantity) => new(money.Amount * quantity);

    public override string ToString() => Amount.ToString("0.00", CultureInfo.InvariantCulture);
}
