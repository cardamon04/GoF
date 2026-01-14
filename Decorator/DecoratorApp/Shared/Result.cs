namespace DecoratorApp.Shared;

public sealed class Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public AppError? Error { get; }

    private Result(T value)
    {
        IsSuccess = true;
        Value = value;
    }

    private Result(AppError error)
    {
        IsSuccess = false;
        Error = error;
    }

    public static Result<T> Ok(T value) => new Result<T>(value);

    public static Result<T> Fail(AppError error) => new Result<T>(error);
}
