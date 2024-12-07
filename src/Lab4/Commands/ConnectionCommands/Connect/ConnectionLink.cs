using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Handlers;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.ConnectionCommands.Connect;

public class ConnectionLink : CommandChainLinkBase
{
    private readonly ConnectCommandBuilder _builder;

    public ConnectionLink(ConnectCommandBuilder builder)
    {
        _builder = builder;
    }

    public override CommandParseResult Handle(IEnumerable<string> tokens)
    {
        using IEnumerator<string> iterator = tokens.GetEnumerator();
        ConnectCommandBuilder builder = _builder.Reset();

        var tryParseOperationName = new OperationNameHandler("connect");
        if (tryParseOperationName.Handle(iterator) is CommandParseResult.UnknownCommand)
            return base.Handle(tokens);

        ICommandPartHandler handlers = new PathHandler(builder)
            .SetNext(new ConnectModeHandler(builder));

        return handlers.Handle(iterator);
    }
}