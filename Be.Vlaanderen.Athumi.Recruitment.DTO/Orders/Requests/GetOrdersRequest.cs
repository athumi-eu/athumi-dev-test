using Be.Vlaanderen.Athumi.Recruitment.Common.Results;
using Be.Vlaanderen.Athumi.Recruitment.DTO.Orders.Dto;
using Mediator;

namespace Be.Vlaanderen.Athumi.Recruitment.DTO.Orders.Requests;

/// <summary>
/// Gets one page of orders, newest first.
/// </summary>
/// <param name="Page">The page number, starting at 1.</param>
/// <param name="PageSize">The number of orders per page (at most 100).</param>
public record GetOrdersRequest(int Page, int PageSize) : IRequest<Result<PagedResultDto<OrderSummaryDto>>>;
