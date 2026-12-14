using Be.Vlaanderen.Athumi.Recruitment.Application.Orders;
using Be.Vlaanderen.Athumi.Recruitment.Common.Results;
using Be.Vlaanderen.Athumi.Recruitment.DataAccess;
using Be.Vlaanderen.Athumi.Recruitment.Domain;
using Be.Vlaanderen.Athumi.Recruitment.Domain.Orders;
using Be.Vlaanderen.Athumi.Recruitment.DTO;
using Be.Vlaanderen.Athumi.Recruitment.DTO.Orders.Dto;
using Be.Vlaanderen.Athumi.Recruitment.DTO.Orders.Requests;
using Be.Vlaanderen.Athumi.Recruitment.Tests.Common;
using Moq;

namespace Be.Vlaanderen.Athumi.Recruitment.Application.Tests.Orders;

[TestClass]
public class WhenTestingGetOrdersRequestHandler : WhenTestingForAsync<GetOrdersRequestHandler>
{
    private const int OrderCount = 12;

    private RecruitmentContext _context = null!;
    private Mock<IRecruitmentUnitOfWork> _unitOfWork = null!;
    private Result<PagedResultDto<OrderSummaryDto>> _result = null!;

    protected override async Task SetupData()
    {
        _context = TestDatabase.CreateContext(nameof(WhenTestingGetOrdersRequestHandler));

        var start = new DateTime(2026, 11, 1, 8, 0, 0, DateTimeKind.Utc);
        for (var i = 0; i < OrderCount; i++)
        {
            _context.Orders.Add(Order.Place(
                    Guid.NewGuid(),
                    $"Customer {i + 1}",
                    [new OrderLineDraft("Tea assortment", 1, 7.95m)],
                    start.AddHours(i))
                .GetDataOrThrowIfInvalid());
        }

        await _context.SaveChangesAsync();
    }

    public override Task Given()
    {
        _unitOfWork = new Mock<IRecruitmentUnitOfWork>();
        _unitOfWork.Setup(unitOfWork => unitOfWork.Orders)
            .Returns(new Repository<RecruitmentContext, Order, Guid>(_context));
        return Task.CompletedTask;
    }

    protected override Task<GetOrdersRequestHandler> For() =>
        Task.FromResult(new GetOrdersRequestHandler(_unitOfWork.Object));

    public override async Task When()
    {
        _result = await Sut.Handle(new GetOrdersRequest(1, 1000), CancellationToken.None);
    }

    [TestCleanup]
    public void Cleanup() => _context.Dispose();

    [TestMethod]
    public void ThenThePageSizeIsLimited()
    {
        _result.GetDataOrThrowIfInvalid().PageSize.Should().Be(GetOrdersRequestHandler.MaxPageSize);
    }

    [TestMethod]
    public void ThenTheTotalCountContainsAllOrders()
    {
        _result.GetDataOrThrowIfInvalid().TotalCount.Should().Be(OrderCount);
    }

    [TestMethod]
    public void ThenTheRequestedPageIsReturned()
    {
        _result.GetDataOrThrowIfInvalid().Page.Should().Be(1);
    }
}
