using Be.Vlaanderen.Athumi.Recruitment.Application.Orders;
using Be.Vlaanderen.Athumi.Recruitment.Common.Database;
using Be.Vlaanderen.Athumi.Recruitment.Common.Results;
using Be.Vlaanderen.Athumi.Recruitment.DataAccess;
using Be.Vlaanderen.Athumi.Recruitment.Domain;
using Be.Vlaanderen.Athumi.Recruitment.Domain.Orders;
using Be.Vlaanderen.Athumi.Recruitment.DTO.Orders.Dto;
using Be.Vlaanderen.Athumi.Recruitment.DTO.Orders.Events;
using Be.Vlaanderen.Athumi.Recruitment.DTO.Orders.Requests;
using Be.Vlaanderen.Athumi.Recruitment.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace Be.Vlaanderen.Athumi.Recruitment.Application.Tests.Orders;

public abstract class WhenTestingPlaceOrderRequestHandler : WhenTestingForAsync<PlaceOrderRequestHandler>
{
    protected static readonly DateTimeOffset Now = new(2026, 11, 23, 9, 0, 0, TimeSpan.Zero);

    protected RecruitmentContext Context = null!;
    protected Mock<IRecruitmentUnitOfWork> UnitOfWork = null!;
    protected Mock<IApplicationBus> ApplicationBus = null!;
    protected Result<OrderDto> Result = null!;

    protected abstract PlaceOrderRequest Request { get; }

    protected override Task SetupData()
    {
        Context = TestDatabase.CreateContext(nameof(WhenTestingPlaceOrderRequestHandler));
        return Task.CompletedTask;
    }

    public override Task Given()
    {
        UnitOfWork = new Mock<IRecruitmentUnitOfWork>();
        UnitOfWork.Setup(unitOfWork => unitOfWork.Orders)
            .Returns(new Repository<RecruitmentContext, Order, Guid>(Context));
        UnitOfWork.Setup(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => Context.SaveChanges());

        ApplicationBus = new Mock<IApplicationBus>();
        return Task.CompletedTask;
    }

    protected override Task<PlaceOrderRequestHandler> For() =>
        Task.FromResult(new PlaceOrderRequestHandler(UnitOfWork.Object, ApplicationBus.Object, new FixedTimeProvider(Now)));

    public override async Task When()
    {
        Result = await Sut.Handle(Request, CancellationToken.None);
    }

    [TestCleanup]
    public void Cleanup() => Context.Dispose();

    [TestClass]
    public class WithAValidOrder : WhenTestingPlaceOrderRequestHandler
    {
        protected override PlaceOrderRequest Request => new()
        {
            CustomerName = "Lotte Peeters",
            Lines =
            [
                new PlaceOrderLineRequest { ProductName = "Coffee beans 1 kg", Quantity = 2, UnitPrice = 18.50m },
                new PlaceOrderLineRequest { ProductName = "Milk frother", Quantity = 1, UnitPrice = 39.99m }
            ]
        };

        [TestMethod]
        public void ThenTheResultIsSuccessful()
        {
            Result.IsSuccess.Should().BeTrue();
            Result.GetDataOrThrowIfInvalid().Total.Should().Be(76.99m);
        }

        [TestMethod]
        public async Task ThenTheOrderIsSaved()
        {
            var saved = await Context.Orders.SingleAsync();
            saved.Id.Should().Be(Result.GetDataOrThrowIfInvalid().Id);
            saved.CustomerName.Value.Should().Be("Lotte Peeters");
            saved.PlacedAtUtc.Should().Be(Now.UtcDateTime);
            saved.Lines.Should().HaveCount(2);
        }

        [TestMethod]
        public void ThenOrderPlacedIsPublishedOnce()
        {
            var orderId = Result.GetDataOrThrowIfInvalid().Id;

            ApplicationBus.Verify(
                bus => bus.Publish(
                    It.Is<OrderPlacedEvent>(e => e.OrderId == orderId && e.CustomerName == "Lotte Peeters" && e.Total == 76.99m),
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }
    }

    [TestClass]
    public class WithAnInvalidOrder : WhenTestingPlaceOrderRequestHandler
    {
        protected override PlaceOrderRequest Request => new()
        {
            CustomerName = "",
            Lines = []
        };

        [TestMethod]
        public void ThenAValidationErrorIsReturned()
        {
            Result.Status.Should().Be(ResultStatus.ValidationError);
            Result.Errors.Select(error => error.Property).Should().BeEquivalentTo("CustomerName", "Lines");
        }

        [TestMethod]
        public async Task ThenNothingIsSaved()
        {
            (await Context.Orders.CountAsync()).Should().Be(0);
        }

        [TestMethod]
        public void ThenNothingIsPublished()
        {
            ApplicationBus.Verify(
                bus => bus.Publish(It.IsAny<OrderPlacedEvent>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }
    }
}
