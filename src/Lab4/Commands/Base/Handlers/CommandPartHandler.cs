using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Handlers;

public abstract class CommandPartHandler : ICommandPartHandler
{
    private protected ICommandPartHandler? Next { get; private set; }

    private protected BaseCommandBuilder Builder { get; }

    protected CommandPartHandler(BaseCommandBuilder builder)
    {
        Builder = builder;
    }

    public ICommandPartHandler SetNext(ICommandPartHandler nextHandler)
    {
        if (Next is null)
            Next = nextHandler;
        else
            Next.SetNext(nextHandler);
        return this;
    }

    public abstract CommandParseResult Handle(IEnumerator<string> iterator);

    protected CommandParseResult GetBuildResult()
    {
        return Builder.Build() switch
        {
            CommandBuildResult.Success success => new CommandParseResult.Success(success.Command),
            CommandBuildResult.Fail fail => new CommandParseResult.WrongSyntax(fail.ErrorMessage),
            _ => throw new ArgumentException("Unexpected case"),
        };
    }
}