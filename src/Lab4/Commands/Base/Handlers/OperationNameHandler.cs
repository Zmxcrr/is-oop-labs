using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Handlers;

public class OperationNameHandler : ICommandPartHandler
{
    private readonly string _expectedName;

    private protected ICommandPartHandler? Next { get; private set; }

    public OperationNameHandler(string expected)
    {
        _expectedName = expected;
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
        if (!iterator.MoveNext() || !iterator.Current.Equals(_expectedName, StringComparison.OrdinalIgnoreCase))
            return new CommandParseResult.UnknownCommand();

        return Next?.Handle(iterator) ?? new CommandParseResult.WrongSyntax("Incomplete command");
    }
}