namespace SoftwareLearningGuide.Core.Business.Exceptions;







public class Result<T> {
    public bool IsSuccess { get; }
    public T? Value { get; }
    public string? Error { get; }

    private Result(T? value, bool isSuccess, string? error) {
        Value = value;
        IsSuccess = isSuccess;
        Error = error;
    }




    public static Result<T> Success(T value) {
        if (value == null)
            throw new ArgumentNullException(nameof(value));

        return new Result<T>(value, true, null);
    }




    public static Result<T> Failure(string error) {
        if (string.IsNullOrWhiteSpace(error))
            throw new ArgumentException("El mensaje de error no puede estar vacío.", nameof(error));

        return new Result<T>(default, false, error);
    }




    public Result<TNew> Map<TNew>(Func<T, Result<TNew>> mapper) {
        if (!IsSuccess)
            return Result<TNew>.Failure(Error!);

        return mapper(Value!);
    }




    public Result<T> Tap(Action<T> action) {
        if (IsSuccess)
            action(Value!);

        return this;
    }




    public T GetValueOrThrow() {
        if (!IsSuccess)
            throw new InvalidOperationException($"Result falló: {Error}");

        return Value!;
    }




    public T GetValueOrDefault(T defaultValue) => IsSuccess ? Value! : defaultValue;

    public override string ToString() => IsSuccess ? $"Success: {Value}" : $"Failure: {Error}";
}




public class Result {
    public bool IsSuccess { get; }
    public string? Error { get; }

    private Result(bool isSuccess, string? error) {
        IsSuccess = isSuccess;
        Error = error;
    }




    public static Result Success() => new(true, null);




    public static Result Failure(string error) {
        if (string.IsNullOrWhiteSpace(error))
            throw new ArgumentException("El mensaje de error no puede estar vacío.", nameof(error));

        return new(false, error);
    }




    public Result Tap(Action action) {
        if (IsSuccess)
            action();

        return this;
    }




    public Result<T> ToResult<T>(T value) {
        if (!IsSuccess)
            return Result<T>.Failure(Error!);

        return Result<T>.Success(value);
    }




    public void GetValueOrThrow() {
        if (!IsSuccess)
            throw new InvalidOperationException($"Result falló: {Error}");
    }

    public override string ToString() => IsSuccess ? "Success" : $"Failure: {Error}";
}
