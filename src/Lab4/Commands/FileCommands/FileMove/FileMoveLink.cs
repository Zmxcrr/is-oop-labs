using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Handlers;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.FileCommands.FileMove;

public class FileMoveLink : CommandChainLinkBase
{
    private readonly FileMoveCommandBuilder _builder;
    private ICommandPartHandler? _handlers;

    public FileMoveLink(FileMoveCommandBuilder builder)
    {
        _builder = builder;
    }

    public override CommandParseResult Handle(IEnumerable<string> tokens)
    {
        IEnumerator<string> iterator = tokens.GetEnumerator();
        FileMoveCommandBuilder builder = _builder.Reset();

        _handlers = new OperationNameHandler("file")
            .SetNext(new OperationNameHandler("move"))
            .SetNext(new PathHandler(builder))
            .SetNext(new DestinationPathHandler(builder));

        return _handlers.Handle(iterator);
    }
}