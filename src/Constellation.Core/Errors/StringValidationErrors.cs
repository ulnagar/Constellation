namespace Constellation.Core.Errors;

using Shared;

public static class StringValidationErrors
{
    public static readonly Func<string, Error> RequiredIsNull = variable => new(
        "ValidationError.String.RequiredIsNull",
        $"The required variable {variable} is null or empty");
}