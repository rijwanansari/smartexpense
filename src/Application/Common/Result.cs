namespace SmartExpense.Application.Common;

public enum ResultError
{
    None,
    Validation,
    Conflict,
}

/// <summary>
/// Outcome of a use case that can fail with one or more errors.
/// Avoids using exceptions for expected failures.
/// </summary>
public sealed class Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public IReadOnlyCollection<string> Errors { get; }
    public ResultError Error { get; }

    private Result(bool isSuccess, T? value, IReadOnlyCollection<string> errors, ResultError error)
    {
        IsSuccess = isSuccess;
        Value = value;
        Errors = errors;
        Error = error;
    }

    public static Result<T> Success(T value) => new(true, value, Array.Empty<string>(), ResultError.None);

    public static Result<T> Failure(IReadOnlyCollection<string> errors) => new(false, default, errors, ResultError.Validation);

    public static Result<T> Conflict(string error) => new(false, default, [error], ResultError.Conflict);
}
