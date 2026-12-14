using System.Diagnostics.CodeAnalysis;
using System.Net;
using Be.Vlaanderen.Athumi.Recruitment.Api.Results;
using Be.Vlaanderen.Athumi.Recruitment.DTO.Notifications;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace Be.Vlaanderen.Athumi.Recruitment.Api.Controllers;

/// <summary>
/// Retrieve notifications. The notifications themselves are created by the Processor.Api.
/// </summary>
[ExcludeFromCodeCoverage]
[ApiController]
[Route("[controller]")]
public class NotificationController(IMediator mediator)
{
    /// <param name="cancellationToken">Token to cancel the request.</param>
    [HttpGet("")]
    [ProducesResponseType((int)HttpStatusCode.OK, Type = typeof(IList<NotificationDto>))]
    public async Task<IActionResult> GetNotifications(CancellationToken cancellationToken)
        => await mediator.Send(new GetNotificationsRequest(), cancellationToken).ToActionResult();
}
