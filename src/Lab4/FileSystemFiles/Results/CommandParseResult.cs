using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

public abstract record CommandParseResult
{
    private CommandParseResult() { }

    public sealed record Success(ICommand Command) : CommandParseResult;

    public sealed record WrongSyntax(string ErrorMessage) : CommandParseResult;

    public sealed record UnknownCommand : CommandParseResult
    {
        public override string ToString()
        {
            return "Unknown command";
        }
    }
}