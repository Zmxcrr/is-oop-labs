namespace Lab5.Application.Contracts.Authentication;

public abstract record LoginResult
{
    private LoginResult() { }

    public sealed record Fail(string Message) : LoginResult;

    public sealed record NotFound : LoginResult;

    public sealed record Success : LoginResult;
}