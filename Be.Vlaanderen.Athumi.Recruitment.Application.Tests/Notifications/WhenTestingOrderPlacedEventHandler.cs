using Be.Vlaanderen.Athumi.Recruitment.Application.Notifications;
using Be.Vlaanderen.Athumi.Recruitment.DataAccess;
using Be.Vlaanderen.Athumi.Recruitment.Domain;
using Be.Vlaanderen.Athumi.Recruitment.Domain.Notifications;
using Be.Vlaanderen.Athumi.Recruitment.DTO.Orders.Events;
using Be.Vlaanderen.Athumi.Recruitment.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Be.Vlaanderen.Athumi.Recruitment.Application.Tests.Notifications;

public abstract class WhenTestingOrderPlacedEventHandler : WhenTestingForAsync<OrderPlacedEventHandler>
{
    protected static readonly DateTimeOffset Now = new(2026, 11, 23, 9, 0, 0, TimeSpan.Zero);

    protected RecruitmentContext Context = null!;
    protected Mock<IRecruitmentUnitOfWork> UnitOfWork = null!;

    protected override Task SetupData()
    {
        Context = TestDatabase.CreateContext(nameof(WhenTestingOrderPlacedEventHandler));
        return Task.CompletedTask;
    }

    public override Task Given()
    {
        UnitOfWork = new Mock<IRecruitmentUnitOfWork>();
        UnitOfWork.Setup(unitOfWork => unitOfWork.Notifications)
            .Returns(new Repository<RecruitmentContext, Notification, Guid>(Context));
        UnitOfWork.Setup(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => Context.SaveChanges());
        return Task.CompletedTask;
    }

    protected override Task<OrderPlacedEventHandler> For() =>
        Task.FromResult(new OrderPlacedEventHandler(
            UnitOfWork.Object,
            new FixedTimeProvider(Now),
            NullLogger<OrderPlacedEventHandler>.Instance));

    [TestCleanup]
    public void Cleanup() => Context.Dispose();

    [TestClass]
    public class WithAValidEvent : WhenTestingOrderPlacedEventHandler
    {
        private readonly Guid _orderId = Guid.NewGuid();

        public override async Task When()
        {
            await Sut.Handle(
                new OrderPlacedEvent(_orderId, "Lotte Peeters", 76.99m, Now.UtcDateTime.AddSeconds(-2)),
                CancellationToken.None);
        }

        [TestMethod]
        public async Task ThenANotificationIsSaved()
        {
            var notification = await Context.Notifications.SingleAsync();
            notification.OrderId.Should().Be(_orderId);
            notification.Message.Should().Be("New order from Lotte Peeters for €76.99");
            notification.CreatedAtUtc.Should().Be(Now.UtcDateTime);
        }
    }

    [TestClass]
    public class WithAnInvalidEvent : WhenTestingOrderPlacedEventHandler
    {
        private Exception? _exception;

        public override async Task When()
        {
            try
            {
                await Sut.Handle(new OrderPlacedEvent(Guid.Empty, "", 10m, Now.UtcDateTime), CancellationToken.None);
            }
            catch (Exception exception)
            {
                _exception = exception;
            }
        }

        [TestMethod]
        public void ThenTheMessageFails()
        {
            _exception.Should().BeOfType<InvalidOperationException>();
        }

        [TestMethod]
        public async Task ThenNothingIsSaved()
        {
            (await Context.Notifications.CountAsync()).Should().Be(0);
        }
    }
}
