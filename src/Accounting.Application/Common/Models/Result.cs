namespace Accounting.Application.Common.Models;

public class Result
{
    private Result(bool succeeded, string? error)
    {
        Succeeded = succeeded;
        Error = error;
    }

    public bool Succeeded { get; }

    public string? Error { get; }

    public static Result Success() => new(true, null);

    public static Result<T> Success<T>(T value) => new(value, true, null);

    public static Result Failure(string error) => new(false, error);

    public static Result<T> Failure<T>(string error) => new(default, false, error);
}

public sealed class Result<T> : Result
{
    internal Result(T? value, bool succeeded, string? error)
        : base(succeeded, error)
    {
        Value = value;
    }

    public T? Value { get; }
}
