using Be.Vlaanderen.Athumi.Recruitment.DTO;
using Be.Vlaanderen.Athumi.Recruitment.DTO.Orders.Dto;
using Be.Vlaanderen.Athumi.Recruitment.DTO.Orders.Requests;

namespace Be.Vlaanderen.Athumi.Recruitment.Application.Orders;

public class GetOrdersRequestHandler(IRecruitmentUnitOfWork unitOfWork)
    : IRequestHandler<GetOrdersRequest, Result<PagedResultDto<OrderSummaryDto>>>
{
    public const int MaxPageSize = 100;

    public async ValueTask<Result<PagedResultDto<OrderSummaryDto>>> Handle(
        GetOrdersRequest request,
        CancellationToken cancellationToken)
    {
        var pageSize = Math.Clamp(request.PageSize, 1, MaxPageSize);

        var totalCount = await unitOfWork.Orders.Count(cancellationToken);

        var orders = await unitOfWork.Orders.PageDescending(
            order => order.PlacedAtUtc,
            request.Page * pageSize,
            pageSize,
            cancellationToken);

        return Result<PagedResultDto<OrderSummaryDto>>.Ok(new PagedResultDto<OrderSummaryDto>
        {
            Items = orders.Select(order => order.ToSummaryDto()).ToList(),
            Page = request.Page,
            PageSize = pageSize,
            TotalCount = totalCount
        });
    }
}
