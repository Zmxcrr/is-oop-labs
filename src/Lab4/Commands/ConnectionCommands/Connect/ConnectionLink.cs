using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Handlers;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.ConnectionCommands.Connect;

public class ConnectionLink : CommandChainLinkBase
{
    private readonly ConnectCommandBuilder _builder;
    private ICommandPartHandler? _handlers;

    public ConnectionLink(ConnectCommandBuilder builder)
    {
        _builder = builder;
    }

    public override CommandParseResult Handle(IEnumerable<string> tokens)
    {
        using IEnumerator<string> iterator = tokens.GetEnumerator();
        ConnectCommandBuilder builder = _builder.Reset();

        _handlers = new OperationNameHandler("connect")
            .SetNext(new PathHandler(builder))
            .SetNext(new ConnectModeHandler(builder));

        return _handlers.Handle(iterator);
    }
}