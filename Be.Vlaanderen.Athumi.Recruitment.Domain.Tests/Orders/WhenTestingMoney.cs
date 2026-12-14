using Be.Vlaanderen.Athumi.Recruitment.Domain.Orders;

namespace Be.Vlaanderen.Athumi.Recruitment.Domain.Tests.Orders;

[TestClass]
public class WhenTestingMoney
{
    [DataTestMethod]
    [DataRow("0")]
    [DataRow("0.01")]
    [DataRow("1234.56")]
    public void ThenValidAmountsAreAccepted(string amount)
    {
        var value = decimal.Parse(amount, System.Globalization.CultureInfo.InvariantCulture);

        Money.Create(value).GetDataOrThrowIfInvalid().Amount.Should().Be(value);
    }

    [TestMethod]
    public void ThenANegativeAmountIsRejected()
    {
        Money.Create(-0.01m).IsSuccess.Should().BeFalse();
    }

    [TestMethod]
    public void ThenMoreThanTwoDecimalsAreRejected()
    {
        Money.Create(1.005m).IsSuccess.Should().BeFalse();
    }

    [TestMethod]
    public void ThenTheSameAmountIsEqual()
    {
        Money.Create(5m).GetDataOrThrowIfInvalid().Should().Be(Money.Create(5.00m).GetDataOrThrowIfInvalid());
    }

    [TestMethod]
    public void ThenAdditionAndMultiplicationWork()
    {
        var result = Money.Rehydrate(2.50m) * 3 + Money.Rehydrate(1m);

        result.Amount.Should().Be(8.50m);
    }
}
