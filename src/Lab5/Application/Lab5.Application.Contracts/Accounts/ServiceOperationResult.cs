namespace Lab5.Application.Contracts.Accounts;

public abstract record ServiceOperationResult
{
    public sealed record Fail(string Message) : ServiceOperationResult;

    public sealed record NotFound : ServiceOperationResult;

    public sealed record Success() : ServiceOperationResult;

    public sealed record Success<T>(T Data) : ServiceOperationResult;
}