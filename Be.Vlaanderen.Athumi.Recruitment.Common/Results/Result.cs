namespace Be.Vlaanderen.Athumi.Recruitment.Common.Results;

public enum ResultStatus
{
    Ok,
    ValidationError,
    NotFound,
    Conflict
}

/// <summary>
/// An error that may be returned to the user, e.g. a broken validation rule.
/// </summary>
public sealed record ErrorMessage(string Message, string Code, string? Property = null, object? Value = null);

/// <summary>
/// Result of a handler or domain operation. Expected failures (validation, not found)
/// are returned as a result instead of throwing an exception.
/// </summary>
public sealed class Result<T>
{
    private readonly T? _data;

    private Result(ResultStatus status, T? data, IReadOnlyList<ErrorMessage> errors)
    {
        Status = status;
        _data = data;
        Errors = errors;
    }

    public ResultStatus Status { get; }

    public IReadOnlyList<ErrorMessage> Errors { get; }

    public bool IsSuccess => Status == ResultStatus.Ok;

    public T GetDataOrThrowIfInvalid() =>
        IsSuccess
            ? _data!
            : throw new InvalidOperationException(
                $"Result is {Status}: {string.Join("; ", Errors.Select(error => error.Message))}");

    public static Result<T> Ok(T data) => new(ResultStatus.Ok, data, []);

    public static Result<T> ValidationError(string message, string? property = null, object? value = null) =>
        new(ResultStatus.ValidationError, default, [new ErrorMessage(message, "400", property, value)]);

    public static Result<T> ValidationError(IEnumerable<ErrorMessage> errors) =>
        new(ResultStatus.ValidationError, default, errors.ToList());

    public static Result<T> NotFound(string message, string? property = null, object? value = null) =>
        new(ResultStatus.NotFound, default, [new ErrorMessage(message, "404", property, value)]);

    public static Result<T> Conflicted(string message, string? property = null, object? value = null) =>
        new(ResultStatus.Conflict, default, [new ErrorMessage(message, "409", property, value)]);

    public Result<TOther> Map<TOther>(Func<T, TOther> map) =>
        IsSuccess
            ? Result<TOther>.Ok(map(_data!))
            : Result<TOther>.Failure(Status, Errors);

    private static Result<T> Failure(ResultStatus status, IReadOnlyList<ErrorMessage> errors) =>
        new(status, default, errors);
}
