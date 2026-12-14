using Be.Vlaanderen.Athumi.Recruitment.Common.Results;
using Be.Vlaanderen.Athumi.Recruitment.Domain.Orders;

namespace Be.Vlaanderen.Athumi.Recruitment.Domain.Tests.Orders;

public abstract class WhenTestingOrder
{
    protected static readonly DateTime PlacedAt = new(2026, 11, 23, 9, 0, 0, DateTimeKind.Utc);

    protected static readonly OrderLineDraft Coffee = new("Coffee beans 1 kg", 2, 18.50m);
    protected static readonly OrderLineDraft Frother = new("Milk frother", 1, 39.99m);

    [TestClass]
    public class WithValidData : WhenTestingOrder
    {
        private readonly Guid _id = Guid.NewGuid();
        private Order _order = null!;

        [TestInitialize]
        public void When()
        {
            _order = Order.Place(_id, "  Lotte Peeters ", [Coffee, Frother], PlacedAt).GetDataOrThrowIfInvalid();
        }

        [TestMethod]
        public void ThenTheOrderHasItsData()
        {
            _order.Id.Should().Be(_id);
            _order.CustomerName.Value.Should().Be("Lotte Peeters");
            _order.PlacedAtUtc.Should().Be(PlacedAt);
            _order.Lines.Should().HaveCount(2);
        }

        [TestMethod]
        public void ThenTheTotalIsTheSumOfAllLines()
        {
            _order.Total.Amount.Should().Be(76.99m);
        }

        [TestMethod]
        public void ThenOrderPlacedIsRaisedOnce()
        {
            var domainEvent = _order.DomainEvents.Should().ContainSingle().Which.Should().BeOfType<OrderPlacedDomainEvent>().Subject;
            domainEvent.OrderId.Should().Be(_id);
            domainEvent.CustomerName.Should().Be("Lotte Peeters");
            domainEvent.Total.Should().Be(76.99m);
            domainEvent.PlacedAtUtc.Should().Be(PlacedAt);
        }

        [TestMethod]
        public void ThenDomainEventsAreDequeuedOnlyOnce()
        {
            _order.DequeueDomainEvents().Should().HaveCount(1);
            _order.DequeueDomainEvents().Should().BeEmpty();
        }
    }

    [TestClass]
    public class WithoutLines : WhenTestingOrder
    {
        [TestMethod]
        public void ThenTheOrderIsRejected()
        {
            var result = Order.Place(Guid.NewGuid(), "Lotte Peeters", [], PlacedAt);

            result.Status.Should().Be(ResultStatus.ValidationError);
            result.Errors.Should().ContainSingle(error => error.Property == "Lines");
        }

        [TestMethod]
        public void ThenMissingLinesAreTreatedAsEmpty()
        {
            Order.Place(Guid.NewGuid(), "Lotte Peeters", null, PlacedAt).IsSuccess.Should().BeFalse();
        }
    }

    [TestClass]
    public class WithSeveralProblems : WhenTestingOrder
    {
        private Result<Order> _result = null!;

        [TestInitialize]
        public void When()
        {
            _result = Order.Place(
                Guid.NewGuid(),
                "",
                [Coffee, new OrderLineDraft("", 0, -1m)],
                PlacedAt);
        }

        [TestMethod]
        public void ThenAllErrorsAreReturnedAtOnce()
        {
            _result.Errors.Select(error => error.Property).Should().BeEquivalentTo(
                "CustomerName",
                "Lines[1].ProductName",
                "Lines[1].Quantity",
                "Lines[1].UnitPrice");
        }

        [TestMethod]
        public void ThenNoOrderIsCreated()
        {
            _result.IsSuccess.Should().BeFalse();
        }
    }

    [TestClass]
    public class WithTooManyLines : WhenTestingOrder
    {
        [TestMethod]
        public void ThenTheOrderIsRejected()
        {
            var lines = Enumerable.Repeat(Coffee, Order.MaxLines + 1).ToList();

            Order.Place(Guid.NewGuid(), "Lotte Peeters", lines, PlacedAt)
                .Errors.Should().ContainSingle(error => error.Property == "Lines");
        }
    }

    [TestClass]
    public class WithInvalidIdOrTime : WhenTestingOrder
    {
        [TestMethod]
        public void ThenAnEmptyIdIsRejected()
        {
            Order.Place(Guid.Empty, "Lotte Peeters", [Coffee], PlacedAt)
                .Errors.Should().ContainSingle(error => error.Property == "Id");
        }

        [TestMethod]
        public void ThenALocalTimeIsRejected()
        {
            var localTime = new DateTime(2026, 11, 23, 10, 0, 0, DateTimeKind.Local);

            Order.Place(Guid.NewGuid(), "Lotte Peeters", [Coffee], localTime)
                .Errors.Should().ContainSingle(error => error.Property == "PlacedAtUtc");
        }
    }
}
