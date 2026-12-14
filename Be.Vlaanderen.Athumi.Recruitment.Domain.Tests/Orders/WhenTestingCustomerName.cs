using Be.Vlaanderen.Athumi.Recruitment.Domain.Orders;

namespace Be.Vlaanderen.Athumi.Recruitment.Domain.Tests.Orders;

[TestClass]
public class WhenTestingCustomerName
{
    [TestMethod]
    public void ThenTheNameIsTrimmed()
    {
        CustomerName.Create("  Jonas Janssens ").GetDataOrThrowIfInvalid().Value.Should().Be("Jonas Janssens");
    }

    [DataTestMethod]
    [DataRow((string?)null)]
    [DataRow("")]
    [DataRow("   ")]
    public void ThenAMissingNameIsRejected(string? name)
    {
        CustomerName.Create(name).IsSuccess.Should().BeFalse();
    }

    [TestMethod]
    public void ThenATooLongNameIsRejected()
    {
        CustomerName.Create(new string('x', CustomerName.MaxLength + 1)).IsSuccess.Should().BeFalse();
    }

    [TestMethod]
    public void ThenNamesWithTheSameValueAreEqual()
    {
        CustomerName.Create("Emma Maes").GetDataOrThrowIfInvalid()
            .Should().Be(CustomerName.Create("Emma Maes").GetDataOrThrowIfInvalid());
    }
}
