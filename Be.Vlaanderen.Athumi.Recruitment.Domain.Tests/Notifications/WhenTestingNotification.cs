using Be.Vlaanderen.Athumi.Recruitment.Domain.Notifications;

namespace Be.Vlaanderen.Athumi.Recruitment.Domain.Tests.Notifications;

[TestClass]
public class WhenTestingNotification
{
    private static readonly Guid OrderId = Guid.NewGuid();
    private static readonly DateTime CreatedAt = new(2026, 11, 23, 9, 0, 0, DateTimeKind.Utc);

    [TestMethod]
    public void ThenANotificationForAPlacedOrderHasAReadableMessage()
    {
        var notification = Notification.ForPlacedOrder(OrderId, "Lotte Peeters", 76.99m, CreatedAt).GetDataOrThrowIfInvalid();

        notification.OrderId.Should().Be(OrderId);
        notification.Message.Should().Be("New order from Lotte Peeters for €76.99");
        notification.CreatedAtUtc.Should().Be(CreatedAt);
        notification.Id.Should().NotBeEmpty();
    }

    [TestMethod]
    public void ThenTheTotalAlwaysHasTwoDecimals()
    {
        Notification.ForPlacedOrder(OrderId, "Jonas Janssens", 10m, CreatedAt)
            .GetDataOrThrowIfInvalid().Message.Should().EndWith("€10.00");
    }

    [TestMethod]
    public void ThenAnEmptyOrderIdIsRejected()
    {
        Notification.ForPlacedOrder(Guid.Empty, "Lotte Peeters", 10m, CreatedAt).IsSuccess.Should().BeFalse();
    }

    [DataTestMethod]
    [DataRow((string?)null)]
    [DataRow("")]
    [DataRow("  ")]
    public void ThenAMissingCustomerNameIsRejected(string? customerName)
    {
        Notification.ForPlacedOrder(OrderId, customerName, 10m, CreatedAt).IsSuccess.Should().BeFalse();
    }

    [TestMethod]
    public void ThenALocalTimeIsRejected()
    {
        var localTime = new DateTime(2026, 11, 23, 10, 0, 0, DateTimeKind.Local);

        Notification.ForPlacedOrder(OrderId, "Lotte Peeters", 10m, localTime).IsSuccess.Should().BeFalse();
    }
}
