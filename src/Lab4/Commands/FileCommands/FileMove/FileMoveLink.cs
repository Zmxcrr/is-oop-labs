using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Handlers;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.FileCommands.FileMove;

public class FileMoveLink : CommandChainLinkBase
{
    private readonly FileMoveCommandBuilder _builder;

    public FileMoveLink(FileMoveCommandBuilder builder)
    {
        _builder = builder;
    }

    public override CommandParseResult Handle(IEnumerable<string> tokens)
    {
        using IEnumerator<string> iterator = tokens.GetEnumerator();
        FileMoveCommandBuilder builder = _builder.Reset();

        var tryParseOperationName = new OperationNameHandler("file");
        if (tryParseOperationName.Handle(iterator) is CommandParseResult.UnknownCommand)
            return base.Handle(tokens);

        var tryParseOperationType = new OperationNameHandler("move");
        if (tryParseOperationType.Handle(iterator) is CommandParseResult.UnknownCommand)
            return base.Handle(tokens);

        ICommandPartHandler handlers = new PathHandler(builder)
            .SetNext(new DestinationMovePathHandler(builder));

        return handlers.Handle(iterator);
    }
}