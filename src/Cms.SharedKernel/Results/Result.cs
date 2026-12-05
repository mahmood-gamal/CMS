using System.Diagnostics.CodeAnalysis;

namespace Cms.SharedKernel.Results;

/// <summary>Outcome of an operation that can fail with an expected <see cref="Results.Error"/>.</summary>
public class Result
{
    protected Result(bool isSuccess, Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        if (isSuccess && error != Error.None)
        {
            throw new ArgumentException("A successful result cannot carry an error.", nameof(error));
        }

        if (!isSuccess && error == Error.None)
        {
            throw new ArgumentException("A failed result must carry an error.", nameof(error));
        }

        IsSuccess = isSuccess;
        Error = error;
    }

    public bool IsSuccess { get; }

    public bool IsFailure => !IsSuccess;

    public Error Error { get; }

    public static Result Success() => new(true, Error.None);

    public static Result Failure(Error error) => new(false, error);

    public static Result<TValue> Success<TValue>(TValue value) => Result<TValue>.Success(value);

    public static Result<TValue> Failure<TValue>(Error error) => Result<TValue>.Failure(error);
}

/// <summary>Outcome of an operation that returns a value on success.</summary>
public sealed class Result<TValue> : Result
{
    private readonly TValue? _value;

    private Result(TValue? value, bool isSuccess, Error error)
        : base(isSuccess, error)
    {
        _value = value;
    }

    /// <summary>The value of a successful result. Throws when the result is a failure.</summary>
    public TValue Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("Cannot read the value of a failed result.");

    [SuppressMessage("Design", "CA1000:Do not declare static members on generic types", Justification = "Factory helper.")]
    public static Result<TValue> Success(TValue value) => new(value, true, Error.None);

    [SuppressMessage("Design", "CA1000:Do not declare static members on generic types", Justification = "Factory helper.")]
    public new static Result<TValue> Failure(Error error) => new(default, false, error);
}
