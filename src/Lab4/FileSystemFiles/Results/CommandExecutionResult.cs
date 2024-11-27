namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

public abstract record CommandExecutionResult
{
    public sealed record Success(string Message) : CommandExecutionResult;

    public sealed record Fail(string ErrorMessage) : CommandExecutionResult;
}