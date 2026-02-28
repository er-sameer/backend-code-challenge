namespace CodeChallenge.Api.Logic;

public class LogicResult<T>
{
    public bool Success { get; private set; }
    public string? Error { get; private set; }
    public T? Data { get; private set; }

    private LogicResult(bool success, T? data, string? error)
    {
        Success = success;
        Data = data;
        Error = error;
    }

    public static LogicResult<T> Ok(T data) =>
        new LogicResult<T>(true, data, null);

    public static LogicResult<T> Fail(string error) =>
        new LogicResult<T>(false, default, error);
}