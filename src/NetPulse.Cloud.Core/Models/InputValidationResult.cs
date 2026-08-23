namespace NetPulse.Cloud.Core.Models;

public sealed record InputValidationResult<T>(
    bool IsValid,
    T? Value,
    string? ErrorCode,
    string? Message)
    where T : class
{
    public static InputValidationResult<T> Success(T value) =>
        new(true, value, null, null);

    public static InputValidationResult<T> Failure(string errorCode, string message) =>
        new(false, null, errorCode, message);
}
