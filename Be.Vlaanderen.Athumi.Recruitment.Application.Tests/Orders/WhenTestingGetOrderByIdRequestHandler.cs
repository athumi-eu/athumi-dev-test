using Be.Vlaanderen.Athumi.Recruitment.Application.Orders;
using Be.Vlaanderen.Athumi.Recruitment.Common.Results;
using Be.Vlaanderen.Athumi.Recruitment.DataAccess;
using Be.Vlaanderen.Athumi.Recruitment.Domain;
using Be.Vlaanderen.Athumi.Recruitment.Domain.Orders;
using Be.Vlaanderen.Athumi.Recruitment.DTO.Orders.Dto;
using Be.Vlaanderen.Athumi.Recruitment.DTO.Orders.Requests;
using Be.Vlaanderen.Athumi.Recruitment.Tests.Common;
using Moq;

namespace Be.Vlaanderen.Athumi.Recruitment.Application.Tests.Orders;

public abstract class WhenTestingGetOrderByIdRequestHandler : WhenTestingForAsync<GetOrderByIdRequestHandler>
{
    protected readonly Guid ExistingOrderId = Guid.NewGuid();

    protected RecruitmentContext Context = null!;
    protected Mock<IRecruitmentUnitOfWork> UnitOfWork = null!;
    protected Result<OrderDto> Result = null!;

    protected abstract Guid RequestedOrderId { get; }

    protected override async Task SetupData()
    {
        Context = TestDatabase.CreateContext(nameof(WhenTestingGetOrderByIdRequestHandler));

        var order = Order.Place(
                ExistingOrderId,
                "Emma Maes",
                [new OrderLineDraft("Kettle", 1, 49m)],
                new DateTime(2026, 11, 20, 14, 0, 0, DateTimeKind.Utc))
            .GetDataOrThrowIfInvalid();

        Context.Orders.Add(order);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public override Task Given()
    {
        UnitOfWork = new Mock<IRecruitmentUnitOfWork>();
        UnitOfWork.Setup(unitOfWork => unitOfWork.Orders)
            .Returns(new Repository<RecruitmentContext, Order, Guid>(Context));
        return Task.CompletedTask;
    }

    protected override Task<GetOrderByIdRequestHandler> For() =>
        Task.FromResult(new GetOrderByIdRequestHandler(UnitOfWork.Object));

    public override async Task When()
    {
        Result = await Sut.Handle(new GetOrderByIdRequest(RequestedOrderId), CancellationToken.None);
    }

    [TestCleanup]
    public void Cleanup() => Context.Dispose();

    [TestClass]
    public class WithAnExistingOrder : WhenTestingGetOrderByIdRequestHandler
    {
        protected override Guid RequestedOrderId => ExistingOrderId;

        [TestMethod]
        public void ThenTheOrderIsReturnedWithItsLines()
        {
            var order = Result.GetDataOrThrowIfInvalid();
            order.Id.Should().Be(ExistingOrderId);
            order.CustomerName.Should().Be("Emma Maes");
            order.Total.Should().Be(49m);
            order.Lines.Should().ContainSingle(line => line.ProductName == "Kettle" && line.LineTotal == 49m);
        }
    }

    [TestClass]
    public class WithAnUnknownOrder : WhenTestingGetOrderByIdRequestHandler
    {
        protected override Guid RequestedOrderId => Guid.NewGuid();

        [TestMethod]
        public void ThenNotFoundIsReturned()
        {
            Result.Status.Should().Be(ResultStatus.NotFound);
        }
    }
}
