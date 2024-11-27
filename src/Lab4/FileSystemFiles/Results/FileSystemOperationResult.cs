namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

public abstract record FileSystemOperationResult
{
    private FileSystemOperationResult() { }

    public sealed record Success() : FileSystemOperationResult;

    public sealed record Success<T>(T Result) : FileSystemOperationResult;

    public sealed record Fail(string ErrorMessage) : FileSystemOperationResult;
}