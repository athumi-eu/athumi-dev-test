using Be.Vlaanderen.Athumi.Recruitment.Domain.Orders;

namespace Be.Vlaanderen.Athumi.Recruitment.Domain.Tests.Orders;

[TestClass]
public class WhenTestingOrderLine
{
    [TestMethod]
    public void ThenAValidLineIsCreatedWithATrimmedNameAndLineTotal()
    {
        var line = OrderLine.Create(new OrderLineDraft("  Kettle  ", 3, 9.99m), 0).GetDataOrThrowIfInvalid();

        line.ProductName.Should().Be("Kettle");
        line.LineTotal.Amount.Should().Be(29.97m);
    }

    [DataTestMethod]
    [DataRow((string?)null)]
    [DataRow("")]
    [DataRow("   ")]
    public void ThenAMissingProductNameIsRejected(string? productName)
    {
        OrderLine.Create(new OrderLineDraft(productName, 1, 9.99m), 2)
            .Errors.Should().ContainSingle(error => error.Property == "Lines[2].ProductName");
    }

    [TestMethod]
    public void ThenATooLongProductNameIsRejected()
    {
        var name = new string('x', OrderLine.ProductNameMaxLength + 1);

        OrderLine.Create(new OrderLineDraft(name, 1, 9.99m), 0).IsSuccess.Should().BeFalse();
    }

    [DataTestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    [DataRow(OrderLine.MaxQuantity + 1)]
    public void ThenAnInvalidQuantityIsRejected(int quantity)
    {
        OrderLine.Create(new OrderLineDraft("Kettle", quantity, 9.99m), 0)
            .Errors.Should().ContainSingle(error => error.Property == "Lines[0].Quantity");
    }

    [TestMethod]
    public void ThenAZeroPriceIsRejected()
    {
        OrderLine.Create(new OrderLineDraft("Kettle", 1, 0m), 0)
            .Errors.Should().ContainSingle(error => error.Property == "Lines[0].UnitPrice");
    }
}
