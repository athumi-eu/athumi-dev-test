using Be.Vlaanderen.Athumi.Recruitment.Common.Results;

namespace Be.Vlaanderen.Athumi.Recruitment.Domain;

public static class ValidationErrorFactory
{
    public static ErrorMessage ValidationError(string message, string property, object? value) =>
        new(message, "400", property, value);
}
