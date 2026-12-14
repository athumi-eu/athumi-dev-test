using Be.Vlaanderen.Athumi.Recruitment.DTO.Orders.Dto;
using Be.Vlaanderen.Athumi.Recruitment.DTO.Orders.Requests;

namespace Be.Vlaanderen.Athumi.Recruitment.Application.Orders;

public class GetOrderByIdRequestHandler(IRecruitmentUnitOfWork unitOfWork)
    : IRequestHandler<GetOrderByIdRequest, Result<OrderDto>>
{
    public async ValueTask<Result<OrderDto>> Handle(GetOrderByIdRequest request, CancellationToken cancellationToken)
    {
        var order = await unitOfWork.Orders.Get(request.OrderId, cancellationToken);

        return order is null
            ? Result<OrderDto>.NotFound("The order was not found.", nameof(request.OrderId), request.OrderId)
            : Result<OrderDto>.Ok(order.ToDto());
    }
}
