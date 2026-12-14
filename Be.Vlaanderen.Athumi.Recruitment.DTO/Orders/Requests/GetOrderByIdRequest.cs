using Be.Vlaanderen.Athumi.Recruitment.Common.Results;
using Be.Vlaanderen.Athumi.Recruitment.DTO.Orders.Dto;
using Mediator;

namespace Be.Vlaanderen.Athumi.Recruitment.DTO.Orders.Requests;

/// <summary>
/// Gets one order, with its lines.
/// </summary>
public record GetOrderByIdRequest(Guid OrderId) : IRequest<Result<OrderDto>>;
