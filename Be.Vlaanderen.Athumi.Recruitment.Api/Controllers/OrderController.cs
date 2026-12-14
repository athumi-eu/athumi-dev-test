using System.Diagnostics.CodeAnalysis;
using System.Net;
using Be.Vlaanderen.Athumi.Recruitment.Api.Results;
using Be.Vlaanderen.Athumi.Recruitment.DTO;
using Be.Vlaanderen.Athumi.Recruitment.DTO.Orders.Dto;
using Be.Vlaanderen.Athumi.Recruitment.DTO.Orders.Requests;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace Be.Vlaanderen.Athumi.Recruitment.Api.Controllers;

/// <summary>
/// Place and retrieve orders.
/// </summary>
[ExcludeFromCodeCoverage]
[ApiController]
[Route("[controller]")]
public class OrderController(IMediator mediator)
{
    /// <param name="page">The page number, starting at 1.</param>
    /// <param name="pageSize">The number of orders per page (at most 100).</param>
    /// <param name="cancellationToken">Token to cancel the request.</param>
    [HttpGet("")]
    [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(PagedResultDto<OrderSummaryDto>))]
    public async Task<IActionResult> GetOrders(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
        => await mediator.Send(new GetOrdersRequest(page, pageSize), cancellationToken).ToActionResult();

    /// <param name="orderId">The order id.</param>
    /// <param name="cancellationToken">Token to cancel the request.</param>
    [HttpGet("{orderId:guid}")]
    [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(OrderDto))]
    [ProducesResponseType((int)HttpStatusCode.NotFound, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> GetOrder(
        [FromRoute] Guid orderId,
        CancellationToken cancellationToken)
        => await mediator.Send(new GetOrderByIdRequest(orderId), cancellationToken).ToActionResult();

    /// <param name="request">The order to place.</param>
    /// <param name="cancellationToken">Token to cancel the request.</param>
    [HttpPost("")]
    [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(OrderDto))]
    [ProducesResponseType((int)HttpStatusCode.BadRequest, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> PlaceOrder(
        [FromBody] PlaceOrderRequest request,
        CancellationToken cancellationToken)
        => await mediator.Send(request, cancellationToken).ToActionResult();
}
