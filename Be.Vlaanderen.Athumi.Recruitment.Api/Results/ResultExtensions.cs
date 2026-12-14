using Be.Vlaanderen.Athumi.Recruitment.Common.Results;
using Microsoft.AspNetCore.Mvc;

namespace Be.Vlaanderen.Athumi.Recruitment.Api.Results;

public static class ResultExtensions
{
    /// <summary>
    /// Translates the result of a handler into an HTTP response.
    /// Errors become a ProblemDetails with the list of validation errors in "errors".
    /// </summary>
    public static async Task<IActionResult> ToActionResult<T>(this ValueTask<Result<T>> pendingResult)
    {
        var result = await pendingResult;

        return result.Status switch
        {
            ResultStatus.Ok => new OkObjectResult(result.GetDataOrThrowIfInvalid()),
            ResultStatus.NotFound => new NotFoundObjectResult(ToProblem(result, StatusCodes.Status404NotFound, "Not found")),
            ResultStatus.Conflict => new ConflictObjectResult(ToProblem(result, StatusCodes.Status409Conflict, "Conflict")),
            _ => new BadRequestObjectResult(ToProblem(result, StatusCodes.Status400BadRequest, "Invalid request"))
        };
    }

    private static ProblemDetails ToProblem<T>(Result<T> result, int status, string title) => new()
    {
        Status = status,
        Title = title,
        Detail = string.Join(" ", result.Errors.Select(error => error.Message)),
        Extensions = { ["errors"] = result.Errors }
    };
}
