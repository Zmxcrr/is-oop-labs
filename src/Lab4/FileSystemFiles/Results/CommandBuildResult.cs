using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

public abstract record CommandBuildResult
{
    private CommandBuildResult() { }

    public sealed record Success(ICommand Command) : CommandBuildResult;

    public sealed record Fail(string ErrorMessage) : CommandBuildResult;
}