namespace MilitaryCharity.Application.Common.Models;

public record Result
{
    public bool IsSuccess { get; init; }
    public string? Error { get; init; }

    public static Result Success() => new() { IsSuccess = true };
    public static Result Failure(string error) => new() { IsSuccess = false, Error = error };
}

public sealed record Result<TValue> : Result
{
    public TValue? Value { get; init; }

    public static Result<TValue> Success(TValue value) =>
        new()
        {
            IsSuccess = true,
            Value = value
        };

    public new static Result<TValue> Failure(string error) =>
        new()
        {
            IsSuccess = false,
            Error = error
        };
}

