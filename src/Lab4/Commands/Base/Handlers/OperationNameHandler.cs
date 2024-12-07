using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Handlers;

public class OperationNameHandler : ICommandPartHandler
{
    private readonly string _expectedToken;

    private ICommandPartHandler? Next { get; set; }

    public OperationNameHandler(string expected)
    {
        _expectedToken = expected;
    }

    public ICommandPartHandler SetNext(ICommandPartHandler nextHandler)
    {
        if (Next is null)
            Next = nextHandler;
        else
            Next.SetNext(nextHandler);
        return this;
    }

    public CommandParseResult Handle(IEnumerator<string> iterator)
    {
        if (!iterator.MoveNext() || !iterator.Current.Equals(_expectedToken, StringComparison.OrdinalIgnoreCase))
            return new CommandParseResult.UnknownCommand();

        return Next is null ? new CommandParseResult.WrongSyntax("incorrect Format") : Next.Handle(iterator);
    }
}